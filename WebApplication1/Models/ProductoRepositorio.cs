using System.Collections.Generic;
using System.Linq;
namespace WebApplication1.Models
    
{
    public class ProductoRepositorio
    {

        // Lista estática en memoria
        private static List<Producto> listaProductos = new List<Producto>();

        // Obtener todos los productos
        public static List<Producto> ObtenerTodos()
        {
            return listaProductos;
        }

        // Obtener producto por Id
        public static Producto ObtenerPorId(int id)
        {
            return listaProductos.FirstOrDefault(p => p.Id == id);
        }

        // Agregar producto
        public static void Agregar(Producto producto)
        {
            // Asignar Id automáticamente si la lista no está vacía
            if (listaProductos.Count > 0)
                producto.Id = listaProductos.Max(p => p.Id) + 1;
            else
                producto.Id = 1;

            listaProductos.Add(producto);
        }

        // Actualizar producto
        public static void Actualizar(Producto producto)
        {
            var existente = ObtenerPorId(producto.Id);
            if (existente != null)
            {
                existente.Nombre = producto.Nombre;
                existente.Precio = producto.Precio;
                existente.Categoria = producto.Categoria;
            }
        }

        // Eliminar producto
        public static void Eliminar(int id)
        {
            var producto = ObtenerPorId(id);
            if (producto != null)
            {
                listaProductos.Remove(producto);
            }
        }
    }


}

