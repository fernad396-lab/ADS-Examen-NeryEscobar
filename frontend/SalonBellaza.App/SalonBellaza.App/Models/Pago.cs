using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string EmpleadoNombre { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
        public decimal MontoPagado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;

        public string MontoTexto => $"L {MontoPagado:N2}";
    }
}
