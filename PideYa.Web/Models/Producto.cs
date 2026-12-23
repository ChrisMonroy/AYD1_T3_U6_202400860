using System.Collections.Generic;
using System.Linq;

namespace PideYa.Web.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class MenuService
    {
        private static List<Producto> _productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Café", Precio = 15.00m, Activo = true },
            new Producto { Id = 2, Nombre = "Sandwich", Precio = 25.00m, Activo = true },
            new Producto { Id = 3, Nombre = "Jugo", Precio = 10.00m, Activo = false }
        };

        public List<Producto> ObtenerTodos() => _productos;
        public List<Producto> ObtenerActivos() => _productos.Where(p => p.Activo).ToList();
        public Producto? Buscar(int id) => _productos.FirstOrDefault(p => p.Id == id);
    }
}