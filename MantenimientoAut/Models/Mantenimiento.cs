using System.ComponentModel.DataAnnotations;

namespace AutoTecCordillera.Models
{
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int IdVehiculo { get; set; }
        public int IdTipoMantenimiento { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; } = string.Empty;
        public int Kilometraje { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string? Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Propiedades de navegación (JOIN)
        public string? PlacaVehiculo { get; set; }
        public string? MarcaVehiculo { get; set; }
        public string? ModeloVehiculo { get; set; }
        public string? VehiculoDetalle => $"{MarcaVehiculo} {ModeloVehiculo}";
        public string? NombreTipoMantenimiento { get; set; }
    }
}