using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models
{
    public class Cita
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public int EmpleadoId { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public decimal TotalPagar { get; set; }
        public string Estado { get; set; } = string.Empty;
        public bool Pagada { get; set; }
        public List<DetalleCita> Detalles { get; set; } = new List<DetalleCita>();

        public string RangoTexto => $"{HoraInicio:HH:mm} - {HoraFin:HH:mm}";
        public string TotalTexto => $"L {TotalPagar:N2}";
    }

    public class DetalleCita
    {
        public int ServicioId { get; set; }
        public string ServicioNombre { get; set; } = string.Empty;
        public decimal PrecioAplicado { get; set; }
        public int DuracionMinutos { get; set; }
    }
}
