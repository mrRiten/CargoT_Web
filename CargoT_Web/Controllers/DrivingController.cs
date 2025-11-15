using System.Security.Claims;
using CargoT_Web.Domain.Entities;
using CargoT_Web.Domain.Models;
using CargoT_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Driver,Admin")]
public class DrivingController : Controller
{
    private readonly CargoTContext _context;

    public DrivingController(CargoTContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // ID текущего пользователя
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return RedirectToAction("Login", "Auth");


        // Профиль водителя
        var driverProfile = await _context.DriverProfiles
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (driverProfile == null)
            return RedirectToAction("Login", "Auth"); // редирект вместо 401

        int driverId = driverProfile.Id;

        var currentOrder = await _context.Orders
            .Include(o => o.Client)
            .Include(o => o.StartPoint)
            .Include(o => o.EndPoint)
            .Where(o => o.AssignedDriverId == driverId && o.Status == OrderStatus.InTransit)
            .OrderBy(o => o.CreatedAt)
            .Select(o => new OrderViewModel
            {
                Id = o.Id,
                Title = o.OrderNumber,
                ClientName = o.Client.FullName,
                Address = $"{o.StartPoint.City}, {o.StartPoint.Street} → {o.EndPoint.City}, {o.EndPoint.Street}",
                Status = o.Status.ToString()
            })
            .FirstOrDefaultAsync();

        var plannedOrders = await _context.Orders
            .Include(o => o.Client)
            .Include(o => o.StartPoint)
            .Include(o => o.EndPoint)
            .Where(o => o.AssignedDriverId == driverId && o.Status == OrderStatus.Assigned)
            .OrderBy(o => o.ScheduledAt)
            .Select(o => new OrderViewModel
            {
                Id = o.Id,
                Title = o.OrderNumber,
                ClientName = o.Client.FullName,
                Address = $"{o.StartPoint.City}, {o.StartPoint.Street} → {o.EndPoint.City}, {o.EndPoint.Street}",
                Status = o.Status.ToString()
            })
            .ToListAsync();

        var completedOrders = await _context.Orders
            .Include(o => o.Client)
            .Include(o => o.StartPoint)
            .Include(o => o.EndPoint)
            .Where(o => o.AssignedDriverId == driverId && o.Status == OrderStatus.Completed)
            .OrderByDescending(o => o.CompletedAt)
            .Select(o => new OrderViewModel
            {
                Id = o.Id,
                Title = o.OrderNumber,
                ClientName = o.Client.FullName,
                Address = $"{o.StartPoint.City}, {o.StartPoint.Street} → {o.EndPoint.City}, {o.EndPoint.Street}",
                Status = o.Status.ToString()
            })
            .ToListAsync();

        var model = new DriverOrdersViewModel
        {
            CurrentOrder = currentOrder,
            PlannedOrders = plannedOrders,
            CompletedOrders = completedOrders
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeOrderStatus([FromBody] ChangeStatusRequest dto)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == dto.OrderId);
        if (order == null) return NotFound();

        if (dto.Status is 4 or 5 or 6)
            order.Status = (OrderStatus)dto.Status;
        else
            return BadRequest("Недопустимый статус");

        if (dto.Status is (int)OrderStatus.Completed)
        {
            order.CompletedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> Routes()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return RedirectToAction("Login", "Auth");

        var driver = await _context.DriverProfiles
            .Include(d => d.Vehicle)
            .ThenInclude(v => v.VehicleType)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (driver == null)
            return Unauthorized();

        var driverVehicle = driver.Vehicle;
        var driverVehicleType = driverVehicle?.VehicleType;

        var rawOrders = await _context.Orders
            .Include(o => o.Client)
            .Include(o => o.StartPoint)
            .Include(o => o.EndPoint)
            .Include(o => o.VehicleType)
            .Where(o => o.Status == OrderStatus.Scheduled && o.AssignedDriverId == null)
            .ToListAsync();

        var routes = rawOrders.Select(o => new AvailableRouteViewModel
        {
            Id = o.Id,
            Title = o.OrderNumber,
            ClientName = o.Client?.FullName,
            Address = $"{o.StartPoint?.City}, {o.StartPoint?.Street} → {o.EndPoint?.City}, {o.EndPoint?.Street}",

            Weight = o.WeightKg,
            Volume = o.VolumeM3,
            Status = o.Status.ToString(),

            VehicleTypeName = o.VehicleType?.Name ?? "Не указан",
            MaxLoad = o.VehicleType?.MaxLoadKg ?? 0,
            MaxVolume = o.VehicleType?.MaxVolumeM3 ?? 0,

            CanFitWeight = driverVehicleType != null && driverVehicleType.MaxLoadKg >= o.WeightKg,
            CanFitVolume = driverVehicleType != null && driverVehicleType.MaxVolumeM3 >= o.VolumeM3
        }).ToList();



        return View(routes);
    }

    [HttpPost]
    public async Task<IActionResult> TakeRoute([FromBody] TakeRouteRequest req)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return RedirectToAction("Login", "Auth");

        var driver = await _context.DriverProfiles.FirstOrDefaultAsync(d => d.UserId == userId);
        if (driver == null) return Unauthorized();

        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == req.OrderId);
        if (order == null) return NotFound();

        if (order.AssignedDriverId != null)
            return BadRequest("Этот маршрут уже занят.");

        order.AssignedDriverId = driver.Id;
        order.Status = OrderStatus.Assigned;
        await _context.SaveChangesAsync();

        return Ok(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> Profile()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdString, out int userId))
            return RedirectToAction("Login", "Auth");

        var driver = await _context.DriverProfiles
            .Include(d => d.User)
            .Include(d => d.DriverLevel)
            .Include(d => d.Vehicle).ThenInclude(v => v.VehicleType)
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (driver == null)
            return Unauthorized();

        // Все заказы водителя
        var orders = await _context.Orders
            .Include(o => o.StartPoint)
            .Include(o => o.EndPoint)
            .Where(o => o.AssignedDriverId == driver.Id)
            .ToListAsync();

        var completed = orders.Where(o => o.Status == OrderStatus.Completed).ToList();

        // Вычисление расстояния
        double totalDistance = 0;
        foreach (var o in completed)
        {
            if (o.StartPoint.Latitude.HasValue && o.StartPoint.Longitude.HasValue &&
                o.EndPoint.Latitude.HasValue && o.EndPoint.Longitude.HasValue)
            {
                totalDistance += Haversine(
                    (double)o.StartPoint.Latitude.Value,
                    (double)o.StartPoint.Longitude.Value,
                    (double)o.EndPoint.Latitude.Value,
                    (double)o.EndPoint.Longitude.Value
                );
            }
        }

        var model = new DriverProfileViewModel
        {
            FirstName = driver.User.FirstName,
            LastName = driver.User.LastName,
            Email = driver.User.Email,
            Phone = driver.User.Phone,

            LevelName = driver.DriverLevel.Name,
            ExperienceYears = driver.ExperienceYears,
            CurrentSalary = driver.CurrentSalary,

            VehicleName = driver.Vehicle?.Model,
            PlateNumber = driver.Vehicle?.PlateNumber,

            TotalOrders = orders.Count,
            CompletedOrders = completed.Count,
            TotalDistanceKm = Math.Round(totalDistance, 2),
            TotalEarned = completed.Sum(o => o.FinalPrice)
        };

        return View(model);
    }

    private double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        double R = 6371;

        double dLat = (lat2 - lat1) * Math.PI / 180;
        double dLon = (lon2 - lon1) * Math.PI / 180;

        lat1 = lat1 * Math.PI / 180;
        lat2 = lat2 * Math.PI / 180;

        double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                   Math.Sin(dLon / 2) * Math.Sin(dLon / 2) * Math.Cos(lat1) * Math.Cos(lat2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return R * c;
    }

}
