using AutoTecCordillera.Models;

namespace AutoTecCordillera.Data
{
    public interface IVehiculoRepository
    {
        Task<List<Vehiculo>> ObtenerTodosAsync();
        Task<bool> ExisteAsync(int id);
    }
}