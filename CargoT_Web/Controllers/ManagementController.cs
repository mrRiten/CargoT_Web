using CargoT_Web.Domain.Entities;
using CargoT_Web.Domain.Models;
using CargoT_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoT_Web.Controllers
{
    [Authorize(Roles = "Manager,Admin")]
    public class ManagementController : Controller
    {
        private readonly CargoTContext _context;

        public ManagementController(CargoTContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1, OrderStatus? status = null, DateTime? date = null)
        {
            int pageSize = 5;

            var query = _context.Orders
                .Include(o => o.Client)
                .Include(o => o.StartPoint)
                .Include(o => o.EndPoint)
                .AsQueryable();

            if (status != null)
                query = query.Where(o => o.Status == status);

            if (date != null)
                query = query.Where(o => o.CreatedAt.Date == date.Value.Date);

            var totalCount = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var vm = new ManagerOrdersViewModel
            {
                Orders = orders,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                FilterStatus = status,
                FilterDate = date
            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return NotFound("Order not found");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            if (status == OrderStatus.Scheduled)
            {
                order.ScheduledAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new { status = order.Status.ToString() });
        }


        [HttpGet]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.StartPoint)
                .Include(o => o.EndPoint)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            return Json(new
            {
                order.Id,
                order.OrderNumber,
                clientId = order.ClientId,
                clientName = order.Client?.CompanyName ?? order.Client?.FullName,
                startPointId = order.StartPointId,
                startPointName = $"{order.StartPoint?.City}, {order.StartPoint?.Street}",
                endPointId = order.EndPointId,
                endPointName = $"{order.EndPoint?.City}, {order.EndPoint?.Street}",
                weightKg = order.WeightKg,
                volumeM3 = order.VolumeM3,
                price = order.Price
            });
        }


        [HttpPost]
        public async Task<IActionResult> SaveOrder([FromBody]OrderDto dto)
        {
            if (dto == null)
                return BadRequest("Данные не переданы");

            // Проверяем клиента
            var client = await _context.Clients
                .FirstOrDefaultAsync(c => c.Id == dto.ClientId);
            if (client == null)
                return BadRequest("Клиент не найден");

            // Проверяем адреса
            var startAddress = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == dto.StartPointId);
            var endAddress = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == dto.EndPointId);
            if (startAddress == null || endAddress == null)
                return BadRequest("Адреса не найдены");

            Order order = null;
            // Пытаемся найти существующий заказ
            if (dto.OrderNumber != string.Empty)
            {
                order = await _context.Orders
                    .FirstOrDefaultAsync(o => o.OrderNumber == dto.OrderNumber);
            }
            

            if (order == null)
            {
                string? orderNumber = null;

                if (dto.OrderNumber == string.Empty)
                {
                    orderNumber = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}";
                }
                else
                {
                    orderNumber = dto.OrderNumber;
                }

                // Создаём новый заказ
                order = new Order
                {
                    OrderNumber = orderNumber,
                    ClientId = client.Id,
                    StartPointId = startAddress.Id,
                    EndPointId = endAddress.Id,
                    WeightKg = dto.WeightKg,
                    VolumeM3 = dto.VolumeM3,
                    Status = OrderStatus.Created,
                    Price = dto.Price,
                    FinalPrice = dto.Price,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Orders.Add(order);
            }
            else
            {
                // Обновляем существующий заказ
                order.ClientId = client.Id;
                order.StartPointId = startAddress.Id;
                order.EndPointId = endAddress.Id;
                order.WeightKg = dto.WeightKg;
                order.VolumeM3 = dto.VolumeM3;
                order.Price = dto.Price;
                order.FinalPrice = dto.FinalPrice ?? dto.Price;
                order.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                orderNumber = order.OrderNumber,
                orderId = order.Id
            });
        }


        [HttpGet]
        public async Task<IActionResult> GetAddresses(string q)
        {
            var items = await _context.Addresses
                .Where(a => q == null
                    || a.City.Contains(q)
                    || a.Street.Contains(q))
                .Select(a => new
                {
                    id = a.Id,
                    name = $"{a.City}, {a.Street}"
                })
                .ToListAsync();

            return Json(items);
        }

        [HttpGet]
        public async Task<IActionResult> GetClients(string q)
        {
            var items = await _context.Clients
                .Where(c => q == null
                    || c.FullName.Contains(q)
                    || c.CompanyName.Contains(q))
                .Select(c => new
                {
                    id = c.Id,
                    name = $"{c.FullName}, {c.CompanyName}"
                })
                .ToListAsync();

            return Json(items);
        }

        [HttpGet]
        public async Task<IActionResult> GetAddressById(int id)
        {
            var a = await _context.Addresses.FindAsync(id);
            return Json(new
            {
                latitude = a.Latitude,
                longitude = a.Longitude
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetClientDiscount(int id)
        {
            var c = await _context.Clients.Include(x => x.DiscountProgram).FirstOrDefaultAsync(x => x.Id == id);

            return Json(new
            {
                percent = c.DiscountProgram?.Percent ?? 0,
                fixedAmount = c.DiscountProgram?.FixedAmount ?? 0
            });
        }

        [HttpPost]
        public async Task<IActionResult> CalculateOrderPrice([FromBody] OrderPriceRequest request)
        {
            var start = await _context.Addresses.FindAsync(request.StartPointId);
            var end = await _context.Addresses.FindAsync(request.EndPointId);
            if (start == null || end == null) return BadRequest("Адреса не найдены");

            double lat1 = (double)start.Latitude;
            double lon1 = (double)start.Longitude;
            double lat2 = (double)end.Latitude;
            double lon2 = (double)end.Longitude;

            double distanceKm = HaversineDistance(lat1, lon1, lat2, lon2);

            var client = await _context.Clients
                .Include(c => c.DiscountProgram)
                .FirstOrDefaultAsync(c => c.Id == request.ClientId);

            double discountPercent = 0;
            double discountFixed = 0;

            // Применяем скидку из активной программы клиента
            if (client?.DiscountProgram != null
                && client.DiscountProgram.IsActive
                && (client.DiscountProgram.StartDate == null || client.DiscountProgram.StartDate <= DateTime.UtcNow)
                && (client.DiscountProgram.EndDate == null || client.DiscountProgram.EndDate >= DateTime.UtcNow))
            {
                discountPercent = (double)client.DiscountProgram.Percent;
                discountFixed = client.DiscountProgram.FixedAmount.HasValue
                                ? (double)client.DiscountProgram.FixedAmount.Value
                                : 0;
            }

            double price = distanceKm * 35; // PRICE_PER_KM
            price *= (1 - discountPercent / 100);
            price -= discountFixed;
            price *= 1.10; // SERVICE_MARKUP

            if (price < 300) price = 300;

            return Ok(new { price = Math.Round(price, 0) });
        }

        public static double HaversineDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Радиус Земли в км
            double dLat = (lat2 - lat1) * Math.PI / 180.0;
            double dLon = (lon2 - lon1) * Math.PI / 180.0;

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1 * Math.PI / 180.0) * Math.Cos(lat2 * Math.PI / 180.0) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c; // расстояние в км
        }


        [HttpGet]
        public async Task<IActionResult> GetVehicleById(int id)
        {
            var vehicle = await _context.Vehicles
                .Include(v => v.VehicleType)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (vehicle == null) return NotFound();

            var driver = await _context.DriverProfiles
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.VehicleId == id);

            return Json(new
            {
                id = vehicle.Id,
                model = vehicle.Model,
                plateNumber = vehicle.PlateNumber,
                vehicleTypeId = vehicle.VehicleTypeId,
                driverId = driver?.Id,
                driverName = driver != null ? $"{driver.User.FirstName} {driver.User.LastName}" : ""
            });
        }


        public async Task<IActionResult> Transport(int? typeId)
        {
            // Базовый запрос по автомобилям с подгрузкой типа
            var vehiclesQuery = _context.Vehicles
                .Include(v => v.VehicleType)
                .AsQueryable();

            // Фильтрация по типу, если передан
            if (typeId != null)
                vehiclesQuery = vehiclesQuery.Where(v => v.VehicleTypeId == typeId);

            var vehicles = await vehiclesQuery
                .OrderBy(v => v.Id)
                .ToListAsync();

            // Подгружаем профили водителей с пользователями
            var driverProfiles = await _context.DriverProfiles
                .Include(dp => dp.User)
                .ToListAsync();

            // Формируем модель для представления
            var model = new ManagerTransportViewModel
            {
                VehicleTypes = await _context.VehicleTypes.ToListAsync(),
                FilterTypeId = typeId,
                Vehicles = vehicles.Select(v =>
                {
                    var dp = driverProfiles.FirstOrDefault(d => d.VehicleId == v.Id);

                    return new VehicleDto
                    {
                        Id = v.Id,
                        Model = v.Model,
                        PlateNumber = v.PlateNumber,
                        VehicleTypeId = v.VehicleTypeId,
                        VehicleTypeName = v.VehicleType?.Name,
                        AssignedDriverId = dp?.Id,
                        AssignedDriverName = dp?.User != null
                            ? $"{dp.User.FirstName} {dp.User.LastName}"
                            : "-"
                    };
                }).ToList()
            };

            return View(model);
        }



        [HttpPost]
        public async Task<IActionResult> SaveVehicle([FromBody] VehicleDto dto)
        {
            Vehicle vehicle;

            if (dto.Id.HasValue && dto.Id.Value > 0)
            {
                vehicle = await _context.Vehicles.FirstOrDefaultAsync(v => v.Id == dto.Id.Value);
                if (vehicle == null)
                    return NotFound();

                vehicle.Model = dto.Model;
                vehicle.PlateNumber = dto.PlateNumber;
                vehicle.VehicleTypeId = dto.VehicleTypeId;
            }
            else
            {
                vehicle = new Vehicle
                {
                    Model = dto.Model,
                    PlateNumber = dto.PlateNumber,
                    VehicleTypeId = dto.VehicleTypeId
                };

                _context.Vehicles.Add(vehicle);
            }

            await _context.SaveChangesAsync();

            if (dto.AssignedDriverId.HasValue)
            {
                var driver = await _context.DriverProfiles.FirstOrDefaultAsync(d => d.Id == dto.AssignedDriverId.Value);
                if (driver != null)
                {
                    driver.VehicleId = vehicle.Id;
                    await _context.SaveChangesAsync();
                }
            }

            return Ok(vehicle);
        }


        [HttpGet]
        public async Task<IActionResult> GetDrivers(string q)
        {
            var drivers = await _context.DriverProfiles
                .Include(d => d.User)
                .Where(d => string.IsNullOrEmpty(q) || d.User.FirstName.Contains(q) || d.User.LastName.Contains(q))
                .Select(d => new
                {
                    id = d.Id,
                    name = d.User.FirstName + " " + d.User.LastName
                }).ToListAsync();

            return Json(drivers);
        }


        // Страница Адресов
        public async Task<IActionResult> Addresses()
        {
            var addresses = await _context.Addresses
                .Select(a => new AddressDto
                {
                    Id = a.Id,
                    Country = a.Country,
                    Region = a.Region,
                    City = a.City,
                    Street = a.Street,
                    PostalCode = a.PostalCode,
                    Latitude = a.Latitude,
                    Longitude = a.Longitude
                }).ToListAsync();

            var model = new ManagerAddressViewModel
            {
                Addresses = addresses
            };

            return View(model);
        }

        // Получить все адреса в JSON
        [HttpGet]
        public async Task<IActionResult> GetAddressesFull()
        {
            var addresses = await _context.Addresses
                .Select(a => new AddressDto
                {
                    Id = a.Id,
                    Country = a.Country,
                    Region = a.Region,
                    City = a.City,
                    Street = a.Street,
                    PostalCode = a.PostalCode,
                    Latitude = a.Latitude,
                    Longitude = a.Longitude
                }).ToListAsync();

            return Json(addresses);
        }

        // Получить один адрес по Id
        [HttpGet]
        public async Task<IActionResult> GetAddressFullById(int id)
        {
            var a = await _context.Addresses.FirstOrDefaultAsync(x => x.Id == id);
            if (a == null) return NotFound();

            return Json(new AddressDto
            {
                Id = a.Id,
                Country = a.Country,
                Region = a.Region,
                City = a.City,
                Street = a.Street,
                PostalCode = a.PostalCode,
                Latitude = a.Latitude,
                Longitude = a.Longitude
            });
        }

        // Сохранение нового или редактирование адреса
        [HttpPost]
        public async Task<IActionResult> SaveAddress([FromBody] AddressDto dto)
        {
            if (dto == null) return BadRequest();

            Address address;

            if (dto.Id > 0)
            {
                address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == dto.Id);
                if (address == null) return NotFound();

                address.Country = dto.Country;
                address.Region = dto.Region;
                address.City = dto.City;
                address.Street = dto.Street;
                address.PostalCode = dto.PostalCode;
                address.Latitude = dto.Latitude;
                address.Longitude = dto.Longitude;
            }
            else
            {
                address = new Address
                {
                    Country = dto.Country,
                    Region = dto.Region,
                    City = dto.City,
                    Street = dto.Street,
                    PostalCode = dto.PostalCode,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude
                };
                _context.Addresses.Add(address);
            }

            await _context.SaveChangesAsync();
            return Ok(address);
        }

        // Удаление адреса
        [HttpPost]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            var address = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id);
            if (address == null) return NotFound();

            _context.Addresses.Remove(address);
            await _context.SaveChangesAsync();
            return Ok();
        }


        [HttpGet("Management/Clients")]
        public async Task<IActionResult> Clients()
        {
            var clients = await _context.Clients
                .Include(c => c.DiscountProgram)
                .ToListAsync();

            var clientDtos = clients.Select(c => new ClientDto
            {
                Id = c.Id,
                FullName = c.FullName,
                CompanyName = c.CompanyName,
                Phone = c.Phone,
                Email = c.Email,
                DiscountProgramId = c.DiscountProgramId,
                DiscountProgramName = c.DiscountProgram?.Name,
                DiscountPercent = c.DiscountProgram?.Percent
            }).ToList();

            var vm = new ManagerClientViewModel
            {
                Clients = clientDtos,
                DiscountPrograms = await _context.DiscountPrograms.Where(d => d.IsActive).ToListAsync()
            };

            return View(vm);
        }


        [HttpPost("SaveClient")]
        public async Task<IActionResult> SaveClient([FromBody] Client dto)
        {
            Client client;
            if (dto.Id > 0)
            {
                client = await _context.Clients.FirstOrDefaultAsync(c => c.Id == dto.Id);
                if (client == null) return NotFound();

                client.FullName = dto.FullName;
                client.CompanyName = dto.CompanyName;
                client.Phone = dto.Phone;
                client.Email = dto.Email;
                client.DiscountProgramId = dto.DiscountProgramId;
            }
            else
            {
                client = new Client
                {
                    FullName = dto.FullName,
                    CompanyName = dto.CompanyName,
                    Phone = dto.Phone,
                    Email = dto.Email,
                    DiscountProgramId = dto.DiscountProgramId
                };
                _context.Clients.Add(client);
            }

            await _context.SaveChangesAsync();
            return Ok(client);
        }

        [HttpGet("GetClient/{id}")]
        public async Task<IActionResult> GetClient(int id)
        {
            var client = await _context.Clients.Include(c => c.DiscountProgram)
                                               .FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();
            return Ok(client);
        }
    }
}
