using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models.Requests
{
    public class CitaRequest
    {
        public int ClienteId { get; set; }
        public int EmpleadoId { get; set; }
        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public List<int> ServicioIds { get; set; } = new List<int>();
    }
}
