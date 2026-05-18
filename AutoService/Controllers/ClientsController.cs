
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoService.Models;
using AutoService.Data;

public class ClientsController : Controller
{
    private readonly AutoServiceContext _context;

    public ClientsController(AutoServiceContext context)
    {
        _context = context;
    }

    // GET: CLIENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Clients.ToListAsync());
    }

    // GET: CLIENTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .FirstOrDefaultAsync(m => m.Id == id);
        if (client == null)
        {
            return NotFound();
        }

        return View(client);
    }

    // GET: CLIENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CLIENTS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,FullName,Phone,Email,Address")] Clients client)
    {
        if (ModelState.IsValid)
        {
            client.RegisteredAt = DateTime.UtcNow; // Устанавливаем UTC
            _context.Add(client);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(client);
    }

    // GET: CLIENTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var client = await _context.Clients.FindAsync(id);
        if (client == null)
        {
            return NotFound();
        }
        return View(client);
    }

    // POST: CLIENTS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Phone,Email,Address")] Clients client)
    {
        if (id != client.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Находим существующего клиента в базе
                var existingClient = await _context.Clients.FindAsync(id);
                if (existingClient == null)
                {
                    return NotFound();
                }

                // Обновляем только нужные поля, сохраняя RegisteredAt как есть (UTC)
                existingClient.FullName = client.FullName;
                existingClient.Phone = client.Phone;
                existingClient.Email = client.Email;
                existingClient.Address = client.Address;

                // RegisteredAt НЕ трогаем — оставляем старую UTC дату

                _context.Update(existingClient);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClientExists(client.Id))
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
        return View(client);
    }

    // GET: CLIENTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .FirstOrDefaultAsync(m => m.Id == id);
        if (client == null)
        {
            return NotFound();
        }

        return View(client);
    }

    // POST: CLIENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client != null)
        {
            _context.Clients.Remove(client);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClientExists(int? id)
    {
        return _context.Clients.Any(e => e.Id == id);
    }
}
