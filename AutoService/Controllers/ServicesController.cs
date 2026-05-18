using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoService.Models;
using AutoService.Data;

public class ServicesController : Controller
{
    private readonly AutoServiceContext _context;

    public ServicesController(AutoServiceContext context)
    {
        _context = context;
    }

    // GET: SERVICES
    public async Task<IActionResult> Index()
    {
        return View(await _context.Services.ToListAsync());
    }

    // GET: SERVICES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(m => m.Id == id);
        if (service == null)
        {
            return NotFound();
        }

        return View(service);
    }

    // GET: SERVICES/Create
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,DurationMinutes")] Service service)
    {
        if (ModelState.IsValid)
        {
            _context.Add(service);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(service);
    }

    // GET: SERVICES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var service = await _context.Services.FindAsync(id);
        if (service == null)
        {
            return NotFound();
        }
        return View(service);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,DurationMinutes")] Service service)
    {
        if (id != service.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(service);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ServiceExists(service.Id))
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
        return View(service);
    }

    // GET: SERVICES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(m => m.Id == id);
        if (service == null)
        {
            return NotFound();
        }

        return View(service);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // 1. Получаем название услуги для сообщения (опционально)
        var service = await _context.Services.FindAsync(id);
        if (service == null)
        {
            return NotFound();
        }

        // 2. Удаляем связи через прямой SQL (обход всех каскадов и триггеров)
        var deleteOrderServicesSql = $"DELETE FROM \"OrderServices\" WHERE \"ServiceId\" = {id}";
        await _context.Database.ExecuteSqlRawAsync(deleteOrderServicesSql);

        // 3. Удаляем саму услугу через прямой SQL
        var deleteServiceSql = $"DELETE FROM \"Services\" WHERE \"Id\" = {id}";
        await _context.Database.ExecuteSqlRawAsync(deleteServiceSql);

        // 4. Возвращаемся к списку
        return RedirectToAction(nameof(Index));
    }
    private bool ServiceExists(int id)
    {
        return _context.Services.Any(e => e.Id == id);
    }
}