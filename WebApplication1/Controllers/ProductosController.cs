using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductosController : Controller
    {
        // Acción Index: lista todos los productos
        public IActionResult Index()
        {
            var productos = ProductoRepositorio.ObtenerTodos();
            return View(productos);
        }

        // Acción Detalles: muestra un producto por Id
        public IActionResult Detalles(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // Acción Crear (GET): muestra formulario
        public IActionResult Crear()
        {
            return View();
        }

        // Acción Crear (POST): registra producto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Crear(Producto producto)
        {
            if (ModelState.IsValid)
            {
                ProductoRepositorio.Agregar(producto);
                return RedirectToAction(nameof(Index)); // PRG
            }
            return View(producto); // si hay errores, vuelve al formulario
        }

        // Acción Editar (GET): muestra formulario con datos
        public IActionResult Editar(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // Acción Editar (POST): actualiza producto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(Producto producto)
        {
            if (ModelState.IsValid)
            {
                ProductoRepositorio.Actualizar(producto);
                return RedirectToAction(nameof(Index)); // PRG
            }
            return View(producto);
        }

        // Acción Eliminar (GET): muestra confirmación
        public IActionResult Eliminar(int id)
        {
            var producto = ProductoRepositorio.ObtenerPorId(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // Acción Eliminar (POST): elimina producto
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarConfirmado(int id)
        {
            ProductoRepositorio.Eliminar(id);
            return RedirectToAction(nameof(Index)); // PRG
        }

    }
}
