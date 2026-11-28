using AutoTecCordillera.Data;
using AutoTecCordillera.Models;

namespace AutoTecCordillera.Services
{
    public interface IMantenimientoService
    {
        Task<List<Mantenimiento>> ListarTodosAsync(string? estado = null, string? busqueda = null);
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);
        Task<MantenimientoViewModel?> ObtenerParaEditarAsync(int id);
        Task<(bool Exito, string Mensaje, int Id)> RegistrarAsync(MantenimientoViewModel modelo);
        Task<(bool Exito, string Mensaje)> ModificarAsync(MantenimientoViewModel modelo);
        Task<(bool Exito, string Mensaje)> CambiarEstadoAsync(int id, string nuevoEstado);
        Task<(bool Exito, string Mensaje)> EliminarAsync(int id);
    }

    public class MantenimientoService : IMantenimientoService
    {
        private readonly IMantenimientoRepository _repo;
        private readonly IVehiculoRepository _vehiculoRepo;
        private readonly ITipoMantenimientoRepository _tipoRepo;
        private readonly ICatalogoService _cat;

        public MantenimientoService(IMantenimientoRepository r, IVehiculoRepository v, ITipoMantenimientoRepository t, ICatalogoService c)
        {
            _repo = r;
            _vehiculoRepo = v;
            _tipoRepo = t;
            _cat = c;
        }

        public Task<List<Mantenimiento>> ListarTodosAsync(string? e = null, string? b = null) => _repo.ObtenerTodosConRelacionesAsync(e, b);

        public Task<Mantenimiento?> ObtenerPorIdAsync(int id) => _repo.ObtenerPorIdAsync(id);

        public async Task<MantenimientoViewModel?> ObtenerParaEditarAsync(int id)
        {
            var e = await _repo.ObtenerPorIdAsync(id);
            if (e == null) return null;
            return new MantenimientoViewModel
            {
                Id = e.Id,
                IdVehiculo = e.IdVehiculo,
                IdTipoMantenimiento = e.IdTipoMantenimiento,
                Fecha = e.Fecha,
                Hora = e.Hora,
                Kilometraje = e.Kilometraje,
                Estado = e.Estado,
                Observaciones = e.Observaciones,
                ListaVehiculos = await _cat.ObtenerVehiculosSelectListAsync(e.IdVehiculo),
                ListaTiposMantenimiento = await _cat.ObtenerTiposMantenimientoSelectListAsync(e.IdTipoMantenimiento)
            };
        }

        public async Task<(bool Exito, string Mensaje, int Id)> RegistrarAsync(MantenimientoViewModel m)
        {
            if (m.Kilometraje < 0) return (false, "El kilometraje no puede ser negativo.", 0);
            if (!await _vehiculoRepo.ExisteAsync(m.IdVehiculo)) return (false, "Vehículo no existe en BD.", 0);
            if (!await _tipoRepo.ExisteAsync(m.IdTipoMantenimiento)) return (false, "Tipo de mantenimiento no existe en BD.", 0);

            var ent = new Mantenimiento
            {
                IdVehiculo = m.IdVehiculo,
                IdTipoMantenimiento = m.IdTipoMantenimiento,
                Fecha = m.Fecha,
                Hora = m.Hora,
                Kilometraje = m.Kilometraje,
                Estado = string.IsNullOrWhiteSpace(m.Estado) ? "Pendiente" : m.Estado,
                Observaciones = m.Observaciones
            };

            var id = await _repo.CrearAsync(ent);
            return (true, $"Mantenimiento #{id} guardado en SQL Server.", id);
        }

        public async Task<(bool Exito, string Mensaje)> ModificarAsync(MantenimientoViewModel m)
        {
            if (m.Kilometraje < 0) return (false, "Kilometraje no puede ser negativo.");
            if (!await _repo.ExisteAsync(m.Id)) return (false, "El registro no existe.");

            var ent = new Mantenimiento
            {
                Id = m.Id,
                IdVehiculo = m.IdVehiculo,
                IdTipoMantenimiento = m.IdTipoMantenimiento,
                Fecha = m.Fecha,
                Hora = m.Hora,
                Kilometraje = m.Kilometraje,
                Estado = m.Estado,
                Observaciones = m.Observaciones
            };

            var ok = await _repo.ActualizarAsync(ent);
            return ok ? (true, "Mantenimiento actualizado en SQL Server.") : (false, "Error al actualizar.");
        }

        public Task<(bool Exito, string Mensaje)> CambiarEstadoAsync(int id, string est) =>
            _repo.CambiarEstadoAsync(id, est).ContinueWith(t => (t.Result, t.Result ? "Estado cambiado." : "Error."));

        public Task<(bool Exito, string Mensaje)> EliminarAsync(int id) =>
            _repo.EliminarAsync(id).ContinueWith(t => (t.Result, t.Result ? "Eliminado de la base de datos." : "Error."));
    }
}