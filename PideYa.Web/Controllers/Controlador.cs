using Microsoft.AspNetCore.Mvc;
using PideYa.Web.Models;
using System.Collections.Generic;

namespace PideYa.Web.Controllers
{
    public class MenuAdminController : Controller
    {
        private readonly MenuService _menu;

        public MenuAdminController()
        {
            _menu = new MenuService();
        }

        public IActionResult Index()
        {
            return View(_menu.ObtenerTodos());
        }

        [HttpPost]
        public IActionResult CambiarEstado(int id)
        {
            var producto = _menu.Buscar(id);
            if (producto != null)
            {
                producto.Activo = !producto.Activo;
            }
            return RedirectToAction(nameof(Index));
        }
    }

    public class MenuController : Controller
    {
        private readonly MenuService _menu;

        public MenuController()
        {
            _menu = new MenuService();
        }

        public IActionResult Index()
        {
            return View(_menu.ObtenerActivos());
        }
    }
}