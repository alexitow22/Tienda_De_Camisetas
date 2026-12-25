using Microsoft.AspNetCore.Mvc;
using TiendaRopa.Models;
using Microsoft.EntityFrameworkCore;


namespace TiendaRopa.Controllers
{
    public class CamisetasViewModelController : Controller
    {
        private readonly Contexto _context;

        public CamisetasViewModelController(Contexto context)
        {
            _context = context;
        }

       
        public IActionResult Index()
        {
            List<CamisetasViewModel> camisetas = _context.Camisetas
                .Select(c => new CamisetasViewModel
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Precio = c.Precio,
                    Color = c.Color,
                    Talla = c.Talla,
                    Imagen = c.Imagen
                }).ToList();

            return View(camisetas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camiseta = await _context.Camisetas.FirstOrDefaultAsync(c => c.Id == id);

            if (camiseta == null)
            {
                return NotFound();
            }

            return View(camiseta);
        }


    }
}
