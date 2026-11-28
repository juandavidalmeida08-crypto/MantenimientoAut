using AutoTecCordillera.Models;

namespace AutoTecCordillera.Data
{
    public interface ITipoMantenimientoRepository
    {
        Task<List<TipoMantenimiento>> ObtenerTodosAsync();
        Task<bool> ExisteAsync(int id);
    }
}