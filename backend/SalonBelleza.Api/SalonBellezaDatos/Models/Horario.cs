using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class Horario
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }

        // 1 = Lunes, 2 = Martes, ... 7 = Domingo
        public int DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool IsActive { get; set; }

        public Empleado Empleado { get; set; } = null!;
    }

}
