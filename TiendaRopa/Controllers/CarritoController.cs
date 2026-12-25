using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaRopa.Models;

namespace TiendaRopa.Controllers
{
    public class CarritoController : Controller
    {

        private readonly Contexto _context;

        public CarritoController(Contexto context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
           var json = HttpContext.Session.GetString("Carrito");

            List<Carritos>? carrito = json != null
                ? System.Text.Json.JsonSerializer.Deserialize<List<Carritos>>(json)
                : new List<Carritos>();

            foreach (var item in carrito)
            {
                item.Camiseta = _context.Camisetas.FirstOrDefault(c => c.Id == item.CamisetaId);
            }

            return View(carrito);
        }


        public IActionResult AgregarAlCarrito(int id)
        {
            var json = HttpContext.Session.GetString("Carrito");

            List<Carritos>? carrito = json != null
                ? System.Text.Json.JsonSerializer.Deserialize<List<Carritos>>(json)
                : new List<Carritos>();


            var camiseta = _context.Camisetas.FirstOrDefault(c => c.Id == id);

            if (camiseta != null)
            {
                var existe = carrito.FirstOrDefault(c => c.CamisetaId == id);

                if (existe != null)
                {
                    existe.Cantidad++;
                }
                else
                {
                    carrito.Add(new Carritos
                    {
                        Fecha = DateTime.Now,
                        CamisetaId = camiseta.Id,
                        Cantidad = 1
                    });

                    
                }

                HttpContext.Session.SetString(
                "Carrito",
                System.Text.Json.JsonSerializer.Serialize(carrito)
                );

               
            }

            return RedirectToAction("Index", "CamisetasViewModel");
        }


        public IActionResult EliminarDelCarrito(int id)
        {

            var json = HttpContext.Session.GetString("Carrito");

            List<Carritos>? carrito = json != null
                ? System.Text.Json.JsonSerializer.Deserialize<List<Carritos>>(json)
                : new List<Carritos>();

            var itemAEliminar = carrito.FirstOrDefault(c => c.CamisetaId == id);

            if (itemAEliminar != null)
            {
                carrito.Remove(itemAEliminar);
                HttpContext.Session.SetString(
                    "Carrito",
                    System.Text.Json.JsonSerializer.Serialize(carrito)
                );
            }

            return RedirectToAction("Index");
        }


    }
}
