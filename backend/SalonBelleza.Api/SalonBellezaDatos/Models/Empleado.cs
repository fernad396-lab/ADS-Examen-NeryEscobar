using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public int EspecialidadId { get; set; }
        public bool IsActive { get; set; }

        public Especialidad Especialidad { get; set; } = null!;
        public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}
