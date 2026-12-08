using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public DateTime FechaPago { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoPagado { get; set; }

        // "Efectivo", "Tarjeta", "Transferencia"
        public string MetodoPago { get; set; } = string.Empty;

        public Cita Cita { get; set; } = null!;
    }
}
