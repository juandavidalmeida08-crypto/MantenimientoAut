using AutoTecCordillera.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AutoTecCordillera.Data
{
    public class MantenimientoRepository : IMantenimientoRepository
    {
        private readonly string _connectionString;

        public MantenimientoRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<Mantenimiento>> ObtenerTodosConRelacionesAsync(string? estado = null, string? busqueda = null)
        {
            var lista = new List<Mantenimiento>();
            var sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora, m.Kilometraje, 
                       m.Estado, m.Observaciones, m.FechaRegistro,
                       v.Placa AS PlacaVehiculo, v.Marca AS MarcaVehiculo, v.Modelo AS ModeloVehiculo,
                       t.Nombre AS NombreTipoMantenimiento
                FROM Mantenimientos m
                INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
                sql += " AND m.Estado = @Estado";

            if (!string.IsNullOrWhiteSpace(busqueda))
                sql += " AND (v.Placa LIKE @Busqueda OR v.Marca LIKE @Busqueda OR t.Nombre LIKE @Busqueda)";

            sql += " ORDER BY m.Fecha DESC, m.Hora DESC;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);

            if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 30).Value = estado;

            if (!string.IsNullOrWhiteSpace(busqueda))
                cmd.Parameters.Add("@Busqueda", SqlDbType.VarChar, 100).Value = $"%{busqueda.Trim()}%";

            await conn.OpenAsync();
            using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                lista.Add(new Mantenimiento
                {
                    Id = r.GetInt32("Id"),
                    IdVehiculo = r.GetInt32("IdVehiculo"),
                    IdTipoMantenimiento = r.GetInt32("IdTipoMantenimiento"),
                    Fecha = r.GetDateTime("Fecha"),
                    Hora = r.GetString("Hora"),
                    Kilometraje = r.GetInt32("Kilometraje"),
                    Estado = r.GetString("Estado"),
                    Observaciones = r.IsDBNull(r.GetOrdinal("Observaciones")) ? null : r.GetString("Observaciones"),
                    FechaRegistro = r.GetDateTime("FechaRegistro"),
                    PlacaVehiculo = r.GetString("PlacaVehiculo"),
                    MarcaVehiculo = r.GetString("MarcaVehiculo"),
                    ModeloVehiculo = r.GetString("ModeloVehiculo"),
                    NombreTipoMantenimiento = r.GetString("NombreTipoMantenimiento")
                });
            }
            return lista;
        }

        public async Task<Mantenimiento?> ObtenerPorIdAsync(int id)
        {
            const string sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora, m.Kilometraje, 
                       m.Estado, m.Observaciones, m.FechaRegistro,
                       v.Placa AS PlacaVehiculo, v.Marca AS MarcaVehiculo, v.Modelo AS ModeloVehiculo,
                       t.Nombre AS NombreTipoMantenimiento
                FROM Mantenimientos m
                INNER JOIN Vehiculos v ON m.IdVehiculo = v.Id
                INNER JOIN TiposMantenimiento t ON m.IdTipoMantenimiento = t.Id
                WHERE m.Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            await conn.OpenAsync();
            using var r = await cmd.ExecuteReaderAsync();
            if (await r.ReadAsync())
            {
                return new Mantenimiento
                {
                    Id = r.GetInt32("Id"),
                    IdVehiculo = r.GetInt32("IdVehiculo"),
                    IdTipoMantenimiento = r.GetInt32("IdTipoMantenimiento"),
                    Fecha = r.GetDateTime("Fecha"),
                    Hora = r.GetString("Hora"),
                    Kilometraje = r.GetInt32("Kilometraje"),
                    Estado = r.GetString("Estado"),
                    Observaciones = r.IsDBNull(r.GetOrdinal("Observaciones")) ? null : r.GetString("Observaciones"),
                    FechaRegistro = r.GetDateTime("FechaRegistro"),
                    PlacaVehiculo = r.GetString("PlacaVehiculo"),
                    MarcaVehiculo = r.GetString("MarcaVehiculo"),
                    ModeloVehiculo = r.GetString("ModeloVehiculo"),
                    NombreTipoMantenimiento = r.GetString("NombreTipoMantenimiento")
                };
            }
            return null;
        }

        public async Task<int> CrearAsync(Mantenimiento m)
        {
            const string sql = @"
                INSERT INTO Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones, FechaRegistro)
                OUTPUT INSERTED.Id
                VALUES (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones, GETDATE());";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            cmd.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
            cmd.Parameters.Add("@Hora", SqlDbType.VarChar, 10).Value = m.Hora;
            cmd.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 30).Value = m.Estado;
            cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 500).Value = (object?)m.Observaciones ?? DBNull.Value;

            await conn.OpenAsync();
            return (int)await cmd.ExecuteScalarAsync();
        }

        public async Task<bool> ActualizarAsync(Mantenimiento m)
        {
            const string sql = @"
                UPDATE Mantenimientos 
                SET IdVehiculo = @IdVehiculo, IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha = @Fecha, Hora = @Hora, Kilometraje = @Kilometraje,
                    Estado = @Estado, Observaciones = @Observaciones
                WHERE Id = @Id;";

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id;
            cmd.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            cmd.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
            cmd.Parameters.Add("@Hora", SqlDbType.VarChar, 10).Value = m.Hora;
            cmd.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 30).Value = m.Estado;
            cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 500).Value = (object?)m.Observaciones ?? DBNull.Value;

            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado)
        {
            const string sql = "UPDATE Mantenimientos SET Estado = @Estado WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 30).Value = nuevoEstado;
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            const string sql = "DELETE FROM Mantenimientos WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM Mantenimientos WHERE Id = @Id;";
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await conn.OpenAsync();
            return ((int?)await cmd.ExecuteScalarAsync() ?? 0) > 0;
        }
    }
}