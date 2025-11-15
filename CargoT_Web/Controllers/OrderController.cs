using System;
using CargoT_Web.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CargoT_Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly CargoTContext _context;

        public OrderController(CargoTContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.StartPoint)
                .Include(o => o.EndPoint)
                .Include(o => o.VehicleType)
                .Include(o => o.AssignedDriver).ThenInclude(d => d.User)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetRoute(int id)
        {
            var order = await _context.Orders
                .Include(o => o.StartPoint)
                .Include(o => o.EndPoint)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return NotFound();

            return Json(new
            {
                start = new
                {
                    lat = order.StartPoint.Latitude,
                    lng = order.StartPoint.Longitude,
                    name = $"{order.StartPoint.City}, {order.StartPoint.Street}"
                },
                end = new
                {
                    lat = order.EndPoint.Latitude,
                    lng = order.EndPoint.Longitude,
                    name = $"{order.EndPoint.City}, {order.EndPoint.Street}"
                }
            });
        }
    }
}
