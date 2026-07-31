using Microsoft.AspNetCore.Mvc;
using CRUDGitFlow.Models;

namespace CRUDGitFlow.Controllers
{
    public class ProductosController : Controller
    {
        private static List<Producto> productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 45000, Cantidad = 5 },
            new Producto { Id = 2, Nombre = "Mouse", Precio = 1200, Cantidad = 20 }
        };

        public IActionResult Index()
        {
            return View(productos);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Producto producto)
        {
            producto.Id = productos.Max(p => p.Id) + 1;

            productos.Add(producto);

            return RedirectToAction("Index");
        }
    }
}