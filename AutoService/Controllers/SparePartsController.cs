
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoService.Models;
using AutoService.Data;

public class SparePartsController : Controller
{
    private readonly AutoServiceContext _context;

    public SparePartsController(AutoServiceContext context)
    {
        _context = context;
    }

    // GET: SPAREPARTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.SpareParts.ToListAsync());
    }

    // GET: SPAREPARTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sparepart = await _context.SpareParts
            .FirstOrDefaultAsync(m => m.Id == id);
        if (sparepart == null)
        {
            return NotFound();
        }

        return View(sparepart);
    }

    // GET: SPAREPARTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SPAREPARTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Article,Price,Stock")] SpareParts sparepart)
    {
        if (ModelState.IsValid)
        {
            _context.Add(sparepart);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(sparepart);
    }

    // GET: SPAREPARTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sparepart = await _context.SpareParts.FindAsync(id);
        if (sparepart == null)
        {
            return NotFound();
        }
        return View(sparepart);
    }

    // POST: SPAREPARTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Article,Price,Stock")] SpareParts sparepart)
    {
        if (id != sparepart.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(sparepart);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SparePartExists(sparepart.Id))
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
        return View(sparepart);
    }

    // GET: SPAREPARTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sparepart = await _context.SpareParts
            .FirstOrDefaultAsync(m => m.Id == id);
        if (sparepart == null)
        {
            return NotFound();
        }

        return View(sparepart);
    }

    // POST: SPAREPARTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var sparepart = await _context.SpareParts.FindAsync(id);
        if (sparepart != null)
        {
            _context.SpareParts.Remove(sparepart);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SparePartExists(int? id)
    {
        return _context.SpareParts.Any(e => e.Id == id);
    }
}
