using Microsoft.AspNetCore.Mvc;
using ApiMvc.Services;
using ApiMvc.Models;

namespace ApiMvc.Controllers
{
    public class LanzamientosController : Controller
    {
        private readonly SpaceXServicio _servicio;

        public LanzamientosController(SpaceXServicio servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index(string buscar)
        {
            var datos = await _servicio.ObtenerLanzamientos();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                datos = datos
                    .Where(l =>
                        !string.IsNullOrEmpty(l.nombre) &&
                        l.nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(datos);
        }
    }
}
