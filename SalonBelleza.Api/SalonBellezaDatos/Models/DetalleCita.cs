using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class DetalleCita
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public int ServicioId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrecioAplicado { get; set; }
        public int DuracionMinutos { get; set; }

        public Cita Cita { get; set; } = null!;
        public Servicio Servicio { get; set; } = null!;
    }
}
