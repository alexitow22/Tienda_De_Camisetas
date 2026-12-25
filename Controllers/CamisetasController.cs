using Microsoft.AspNetCore.Mvc;
using TiendaRopa.Models;
using TiendaRopa.Data;

namespace TiendaRopa.Controllers
{
    public class CamisetasController : Controller
    {
        private readonly Contexto _contexto;

        public CamisetasController(Contexto contexto)
        {
            _contexto = contexto;
        }

        // GET: Camisetas
        public async Task<IActionResult> Index()
        {
            return View(await _contexto.Camisetas.ToListAsync());
        }

        // GET: Camisetas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camiseta = await _contexto.Camisetas.FindAsync(id);
            if (camiseta == null)
            {
                return NotFound();
            }

            return View(camiseta);
        }

        // GET: Camisetas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Camisetas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nombre,Descripcion,Precio")] Camisetas camiseta)
        {
            if (ModelState.IsValid)
            {
                _contexto.Add(camiseta);
                await _contexto.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(camiseta);
        }

        // GET: Camisetas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camiseta = await _contexto.Camisetas.FindAsync(id);
            if (camiseta == null)
            {
                return NotFound();
            }

            return View(camiseta);
        }

        // POST: Camisetas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Precio")] Camisetas camiseta)
        {
            if (id != camiseta.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _contexto.Update(camiseta);
                    await _contexto.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CamisetasExists(camiseta.Id))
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

            return View(camiseta);
        }

        // GET: Camisetas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camiseta = await _contexto.Camisetas.FindAsync(id);
            if (camiseta == null)
            {
                return NotFound();
            }

            return View(camiseta);
        }

        // POST: Camisetas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var camiseta = await _contexto.Camisetas.FindAsync(id);
            if (camiseta != null)
            {
                _contexto.Camisetas.Remove(camiseta);
            }

            await _contexto.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CamisetasExists(int id)
        {
            return _contexto.Camisetas.Any(e => e.Id == id);
        }
    }
}