using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
