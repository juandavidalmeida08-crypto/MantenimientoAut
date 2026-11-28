using AutoTecCordillera.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoTecCordillera.Services
{
    public interface ICatalogoService
    {
        Task<List<SelectListItem>> ObtenerVehiculosSelectListAsync(int? seleccionadoId = null);
        Task<List<SelectListItem>> ObtenerTiposMantenimientoSelectListAsync(int? seleccionadoId = null);
    }

    public class CatalogoService : ICatalogoService
    {
        private readonly IVehiculoRepository _vehiculoRepo;
        private readonly ITipoMantenimientoRepository _tipoRepo;

        public CatalogoService(IVehiculoRepository v, ITipoMantenimientoRepository t)
        {
            _vehiculoRepo = v;
            _tipoRepo = t;
        }

        public async Task<List<SelectListItem>> ObtenerVehiculosSelectListAsync(int? seleccionadoId = null)
        {
            var vehiculos = await _vehiculoRepo.ObtenerTodosAsync();
            var items = new List<SelectListItem> { new() { Value = "", Text = "-- Seleccione un Vehículo (Placa) --" } };
            items.AddRange(vehiculos.Select(v => new SelectListItem
            {
                Value = v.Id.ToString(),
                Text = $"{v.Placa} | {v.Marca} {v.Modelo} ({v.Anio})",
                Selected = seleccionadoId.HasValue && v.Id == seleccionadoId.Value
            }));
            return items;
        }

        public async Task<List<SelectListItem>> ObtenerTiposMantenimientoSelectListAsync(int? seleccionadoId = null)
        {
            var tipos = await _tipoRepo.ObtenerTodosAsync();
            var items = new List<SelectListItem> { new() { Value = "", Text = "-- Seleccione Tipo de Servicio --" } };
            items.AddRange(tipos.Select(t => new SelectListItem
            {
                Value = t.Id.ToString(),
                Text = t.Nombre,
                Selected = seleccionadoId.HasValue && t.Id == seleccionadoId.Value
            }));
            return items;
        }
    }
}