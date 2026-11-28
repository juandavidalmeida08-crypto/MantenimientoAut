using AutoTecCordillera.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoTecCordillera.Data
{
    public class TipoMantenimientoRepository : ITipoMantenimientoRepository
    {
        private readonly string _connectionString;

        public TipoMantenimientoRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<TipoMantenimiento>> ObtenerTodosAsync()
        {
            var lista = new List<TipoMantenimiento>();
            const string sql = "SELECT Id, Nombre, Descripcion FROM TiposMantenimiento ORDER BY Nombre;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = reader.GetInt32("Id"),
                    Nombre = reader.GetString("Nombre"),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion")) ? null : reader.GetString("Descripcion")
                });
            }
            return lista;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM TiposMantenimiento WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await conn.OpenAsync();
            return ((int?)await cmd.ExecuteScalarAsync() ?? 0) > 0;
        }
    }
}