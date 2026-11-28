using AutoTecCordillera.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoTecCordillera.Data
{
    public class VehiculoRepository : IVehiculoRepository
    {
        private readonly string _connectionString;

        public VehiculoRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<Vehiculo>> ObtenerTodosAsync()
        {
            var lista = new List<Vehiculo>();
            const string sql = "SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje FROM Vehiculos ORDER BY Placa;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new Vehiculo
                {
                    Id = reader.GetInt32("Id"),
                    Placa = reader.GetString("Placa"),
                    Marca = reader.GetString("Marca"),
                    Modelo = reader.GetString("Modelo"),
                    Anio = reader.GetInt32("Anio"),
                    Kilometraje = reader.GetInt32("Kilometraje")
                });
            }
            return lista;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM Vehiculos WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await conn.OpenAsync();
            return ((int?)await cmd.ExecuteScalarAsync() ?? 0) > 0;
        }
    }
}