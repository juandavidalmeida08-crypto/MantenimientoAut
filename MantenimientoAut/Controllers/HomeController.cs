using AutoTecCordillera.Data;
using AutoTecCordillera.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoTecCordillera.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMantenimientoService _service;
        private readonly IVehiculoRepository _vehiculos;
        private readonly ITipoMantenimientoRepository _tipos;

        public HomeController(IMantenimientoService s, IVehiculoRepository v, ITipoMantenimientoRepository t)
        {
            _service = s;
            _vehiculos = v;
            _tipos = t;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Vehiculos = await _vehiculos.ObtenerTodosAsync();
            ViewBag.Tipos = await _tipos.ObtenerTodosAsync();
            var lista = await _service.ListarTodosAsync();
            return View(lista);
        }
    }
}