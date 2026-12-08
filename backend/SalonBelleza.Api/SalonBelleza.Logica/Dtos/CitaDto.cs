using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class CitaDto
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int EmpleadoId { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public decimal TotalPagar { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool Pagada { get; set; }
        public List<DetalleCitaDto> Detalles { get; set; } = new List<DetalleCitaDto>();
    }

    public class DetalleCitaDto
    {
        public int ServicioId { get; set; }
        public string ServicioNombre { get; set; } = string.Empty;
        public decimal PrecioAplicado { get; set; }
        public int DuracionMinutos { get; set; }
    }

    public class CreateCitaDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un cliente válido.")]
        public int ClienteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un empleado válido.")]
        public int EmpleadoId { get; set; }

        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }

        [Required, MinLength(1, ErrorMessage = "Debe seleccionar al menos un servicio.")]
        public List<int> ServicioIds { get; set; } = new List<int>();
    }

    // Reprogramar una cita: cambia empleado, fecha, hora y/o servicios (el cliente no cambia)
    public class UpdateCitaDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un empleado válido.")]
        public int EmpleadoId { get; set; }

        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }

        [Required, MinLength(1, ErrorMessage = "Debe seleccionar al menos un servicio.")]
        public List<int> ServicioIds { get; set; } = new List<int>();
    }

}
