using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class PagoDto
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string EmpleadoNombre { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
        public decimal MontoPagado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
    }

    public class CreatePagoDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una cita válida.")]
        public int CitaId { get; set; }

        [Required, MaxLength(30)]
        public string MetodoPago { get; set; } = string.Empty;
    }
}
