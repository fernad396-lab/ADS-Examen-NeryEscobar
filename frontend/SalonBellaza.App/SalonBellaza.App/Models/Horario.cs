using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models
{
    public class Horario
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public int DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool IsActive { get; set; }

        private static readonly string[] Dias = { "", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

        public string DiaTexto => DiaSemana >= 1 && DiaSemana <= 7 ? Dias[DiaSemana] : "?";
        public string RangoTexto => $"{HoraInicio:HH:mm} - {HoraFin:HH:mm}";
    }
}
