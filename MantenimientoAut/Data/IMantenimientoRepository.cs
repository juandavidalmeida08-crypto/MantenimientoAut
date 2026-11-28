using AutoTecCordillera.Models;

namespace AutoTecCordillera.Data
{
    public interface IMantenimientoRepository
    {
        Task<List<Mantenimiento>> ObtenerTodosConRelacionesAsync(string? filtroEstado = null, string? busqueda = null);
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(Mantenimiento m);
        Task<bool> ActualizarAsync(Mantenimiento m);
        Task<bool> CambiarEstadoAsync(int id, string nuevoEstado);
        Task<bool> EliminarAsync(int id);
        Task<bool> ExisteAsync(int id);
    }
}