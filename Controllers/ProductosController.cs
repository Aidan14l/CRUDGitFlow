using Microsoft.AspNetCore.Mvc;
using CRUDGitFlow.Models;

namespace CRUDGitFlow.Controllers
{
    public class ProductosController : Controller
    {
        // Lista en memoria
        private static List<Producto> productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 45000, Cantidad = 5 },
            new Producto { Id = 2, Nombre = "Mouse", Precio = 1200, Cantidad = 20 }
        };

        // LISTAR
        public IActionResult Index(string buscar)
        {
            var lista = productos;

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                lista = productos
                    .Where(p => p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(lista);
        }

        // CREAR (GET)
        public IActionResult Crear()
        {
            return View();
        }

        // CREAR (POST)
        [HttpPost]
        public IActionResult Crear(Producto producto)
        {
            producto.Id = productos.Max(p => p.Id) + 1;
            productos.Add(producto);

            return RedirectToAction("Index");
        }

        // EDITAR (GET)
        public IActionResult Editar(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // EDITAR (POST)
        [HttpPost]
        public IActionResult Editar(Producto producto)
        {
            var existente = productos.FirstOrDefault(p => p.Id == producto.Id);

            if (existente == null)
            {
                return NotFound();
            }

            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;
            existente.Cantidad = producto.Cantidad;

            return RedirectToAction("Index");
        }

        // ELIMINAR
        public IActionResult Eliminar(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);

            if (producto != null)
            {
                productos.Remove(producto);
            }

            return RedirectToAction("Index");
        }
    }
}