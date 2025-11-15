using System.Reflection;
using CargoT_Web.Domain.Entities;
using CargoT_Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoT_Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly CargoTContext _context;

        public AdminController(CargoTContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminTablesViewModel
            {
                Users = await _context.Users.ToListAsync(),
                UserLevels = await _context.UserLevels.ToListAsync(),

                Drivers = await _context.DriverProfiles
                    .Include(x => x.User)
                    .Include(x => x.DriverLevel)
                    .Include(x => x.Vehicle)
                    .ToListAsync(),
                DriverLevels = await _context.DriverLevels.ToListAsync(),

                Vehicles = await _context.Vehicles.Include(v => v.VehicleType).ToListAsync(),
                VehicleTypes = await _context.VehicleTypes.ToListAsync(),

                Clients = await _context.Clients.Include(c => c.DiscountProgram).ToListAsync(),
                Discounts = await _context.DiscountPrograms.ToListAsync(),

                Addresses = await _context.Addresses.ToListAsync(),

                Orders = await _context.Orders
                    .Include(o => o.Client)
                    .Include(o => o.StartPoint)
                    .Include(o => o.EndPoint)
                    .ToListAsync(),

                Payments = await _context.Payments.Include(p => p.Order).ToListAsync(),
                Feedbacks = await _context.Feedbacks.Include(f => f.Order).ToListAsync(),

                Logs = await _context.SystemLogs.ToListAsync()
            };

            return View(model);
        }

        // ✅ Универсальная выдача таблиц
        [HttpGet]
        public async Task<IActionResult> GetTable(string table)
        {
            var type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == table);

            if (type == null)
                return Json(new { error = "TABLE NOT FOUND" });

            // Получаем DbSet<T>
            var set = _context.GetType()
                .GetMethod("Set", Type.EmptyTypes)
                .MakeGenericMethod(type)
                .Invoke(_context, null);

            // Преобразуем к IQueryable<T>
            var queryable = set as IQueryable;

            // Вызываем ToListAsync<T>()
            var toListAsync = typeof(EntityFrameworkQueryableExtensions)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .First(m => m.Name == "ToListAsync" && m.GetParameters().Length == 2)
                .MakeGenericMethod(type);

            var task = (Task)toListAsync.Invoke(null, new object[] { queryable, CancellationToken.None });

            await task.ConfigureAwait(false);
            var list = task.GetType().GetProperty("Result").GetValue(task);

            return Json(list);
        }

        // ✅ Выдача одной записи
        [HttpGet]
        public async Task<IActionResult> GetEntity(string table, int id)
        {
            var type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == table);

            if (type == null)
                return NotFound();

            var entity = await _context.FindAsync(type, id);

            if (entity == null)
                return NotFound();

            return Json(entity);
        }

        // ✅ Создание / обновление записи
        [HttpPost]
        public async Task<IActionResult> SaveEntity(string table, [FromBody] Dictionary<string, object> dto)
        {
            var type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == table);

            if (type == null)
                return NotFound();

            int id = Convert.ToInt32(dto["Id"]);
            dto.Remove("Id");

            object entity;

            if (id == 0)
            {
                entity = Activator.CreateInstance(type);
            }
            else
            {
                entity = await _context.FindAsync(type, id);
                if (entity == null)
                    return NotFound();
            }

            foreach (var prop in type.GetProperties())
            {
                if (!dto.ContainsKey(prop.Name))
                    continue;

                var val = dto[prop.Name];
                if (val == null) continue;

                object converted =
                    Convert.ChangeType(val, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);

                prop.SetValue(entity, converted);
            }

            if (id == 0)
                _context.Add(entity);
            else
                _context.Update(entity);

            await _context.SaveChangesAsync();
            return Ok();
        }

        // ✅ Удаление
        [HttpPost]
        public async Task<IActionResult> Delete(string table, int id)
        {
            var type = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t => t.Name == table);

            if (type == null)
                return NotFound();

            var entity = await _context.FindAsync(type, id);

            if (entity == null)
                return NotFound();

            _context.Remove(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
