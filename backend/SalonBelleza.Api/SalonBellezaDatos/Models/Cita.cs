using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class Cita
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public int EmpleadoId { get; set; }
        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPagar { get; set; }

        // "Solicitud", "Confirmada", "Completada", "Cancelada"
        public string Estado { get; set; } = string.Empty;

        public Cliente Cliente { get; set; } = null!;
        public Empleado Empleado { get; set; } = null!;
        public ICollection<DetalleCita> Detalles { get; set; } = new List<DetalleCita>();
        public Pago? Pago { get; set; }
    }
}
