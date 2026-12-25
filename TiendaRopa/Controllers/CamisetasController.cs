
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaRopa.Models;

namespace TiendaRopa.Controllers
{

    [Authorize(Roles = "Admin")]
    public class CamisetasController : Controller
    {
        private readonly Contexto _context;

        public CamisetasController(Contexto context)
        {
            _context = context;
        }

    // GET: CAMISETASS
        public async Task<IActionResult> Index()
        {
            return View(await _context.Camisetas.ToListAsync());
        }

    // GET: CAMISETASS/Details/5
        public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var camisetas = await _context.Camisetas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (camisetas == null)
        {
            return NotFound();
        }

        return View(camisetas);
    }

    // GET: CAMISETASS/Create
        public IActionResult Create()
    {
        return View();
    }

    // POST: CAMISETASS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Precio,Color,Talla,Imagen")] Camisetas camisetas)
    {
        if (ModelState.IsValid)
        {
            _context.Add(camisetas);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(camisetas);
    }

    // GET: CAMISETASS/Edit/5
        public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var camisetas = await _context.Camisetas.FindAsync(id);
        if (camisetas == null)
        {
            return NotFound();
        }
        return View(camisetas);
    }

    // POST: CAMISETASS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombre,Descripcion,Precio,Color,Talla,Imagen")] Camisetas camisetas)
    {
        if (id != camisetas.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(camisetas);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CamisetasExists(camisetas.Id))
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
        return View(camisetas);
    }

    // GET: CAMISETASS/Delete/5
        public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var camisetas = await _context.Camisetas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (camisetas == null)
        {
            return NotFound();
        }

        return View(camisetas);
    }

    // POST: CAMISETASS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var camisetas = await _context.Camisetas.FindAsync(id);
        if (camisetas != null)
        {
            _context.Camisetas.Remove(camisetas);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

        private bool CamisetasExists(int? id)
        {
            return _context.Camisetas.Any(e => e.Id == id);
        }
    }
}
