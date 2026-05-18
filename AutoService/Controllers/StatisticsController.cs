using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoService.Data;
using AutoService.Models;

namespace AutoService.Controllers
{
    public class StatisticsController : Controller
    {
        private readonly AutoServiceContext _context;

        public StatisticsController(AutoServiceContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Общее количество клиентов
            var totalClients = await _context.Clients.CountAsync();

            // Общее количество автомобилей
            var totalCars = await _context.Cars.CountAsync();

            // Общее количество услуг
            var totalServices = await _context.Services.CountAsync();

            // Общее количество заказов
            var totalOrders = await _context.Orders.CountAsync();

            // Сумма всех заказов
            var totalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount);

            // Заказы по статусам
            var newOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.New);
            var inProgressOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.InProgress);
            var completedOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Completed);
            var cancelledOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Cancelled);

            // Последние 5 заказов
            var recentOrders = await _context.Orders
                .Include(o => o.Client)
                .OrderByDescending(o => o.CreatedAt)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalClients = totalClients;
            ViewBag.TotalCars = totalCars;
            ViewBag.TotalServices = totalServices;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.NewOrders = newOrders;
            ViewBag.InProgressOrders = inProgressOrders;
            ViewBag.CompletedOrders = completedOrders;
            ViewBag.CancelledOrders = cancelledOrders;

            return View(recentOrders);
        }
    }
}