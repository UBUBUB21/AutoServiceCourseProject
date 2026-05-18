using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoService.Models;
using AutoService.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
public class OrdersController : Controller
{
    private readonly AutoServiceContext _context;

    public OrdersController(AutoServiceContext context)
    {
        _context = context;
    }

    // GET: ORDERS
    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.Client)
            .Include(o => o.OrderServices)
            .ThenInclude(os => os.Service)
            .ToListAsync();
        return View(orders);
    }

    // GET: ORDERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // GET: ORDERS/Create
    public IActionResult Create()
    {
        ViewBag.ClientId = new SelectList(_context.Clients, "Id", "FullName");
        ViewBag.Services = new SelectList(_context.Services, "Id", "Name");
        return View();
    }

    // POST: ORDERS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,CreatedAt,Status,TotalAmount,Note,ClientId")] Order order, int[] selectedServices)
    {
        if (ModelState.IsValid)
        {
            order.CreatedAt = DateTime.UtcNow;
            _context.Add(order);
            await _context.SaveChangesAsync();

            // Добавляем выбранные услуги в заказ
            if (selectedServices != null)
            {
                foreach (var serviceId in selectedServices)
                {
                    var service = await _context.Services.FindAsync(serviceId);
                    if (service != null)
                    {
                        var orderService = new OrderService
                        {
                            OrderId = order.Id,
                            ServiceId = serviceId,
                            Quantity = 1,
                            UnitPrice = service.Price
                        };
                        _context.OrderServices.Add(orderService);
                    }
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        ViewBag.ClientId = new SelectList(_context.Clients, "Id", "FullName", order.ClientId);
        ViewBag.Services = new SelectList(_context.Services, "Id", "Name");
        return View(order);
    }

    // GET: ORDERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .Include(o => o.Client)
            .Include(o => o.OrderServices)
            .ThenInclude(os => os.Service)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        ViewBag.ClientId = new SelectList(_context.Clients, "Id", "FullName", order.ClientId);
        ViewBag.Services = new SelectList(_context.Services, "Id", "Name");

        return View(order);
    }

    // POST: ORDERS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Status,TotalAmount,Note,ClientId")] Order order)
    {
        if (id != order.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Находим существующий заказ в базе
                var existingOrder = await _context.Orders.FindAsync(id);
                if (existingOrder == null)
                {
                    return NotFound();
                }

                // Обновляем только нужные поля, не трогая CreatedAt
                existingOrder.ClientId = order.ClientId;
                existingOrder.Status = order.Status;
                existingOrder.TotalAmount = order.TotalAmount;
                existingOrder.Note = order.Note;

                _context.Update(existingOrder);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(order.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }

        ViewBag.ClientId = new SelectList(_context.Clients, "Id", "FullName", order.ClientId);
        return View(order);
    }

    // GET: ORDERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);
        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    // POST: ORDERS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order != null)
        {
            _context.Orders.Remove(order);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OrderExists(int id)
    {
        return _context.Orders.Any(e => e.Id == id);
    }
}
