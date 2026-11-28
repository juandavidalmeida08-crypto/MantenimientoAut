using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoTecCordillera.Models
{
    public class MantenimientoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Seleccione un vehículo")]
        [Range(1, int.MaxValue, ErrorMessage = "Vehículo no válido")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de mantenimiento")]
        [Range(1, int.MaxValue, ErrorMessage = "Tipo de servicio no válido")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "La fecha es requerida")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La hora es requerida")]
        public string Hora { get; set; } = "09:00";

        [Required]
        [Range(0, 1500000, ErrorMessage = "Kilometraje no puede ser negativo")]
        public int Kilometraje { get; set; }

        [Required]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500)]
        public string? Observaciones { get; set; }

        public IEnumerable<SelectListItem>? ListaVehiculos { get; set; }
        public IEnumerable<SelectListItem>? ListaTiposMantenimiento { get; set; }

        public static readonly List<string> EstadosDisponibles = new()
        {
            "Pendiente", "En Revisión", "En Proceso", "Finalizado", "Cancelado"
        };
    }
}