namespace SalonBellaza.App.Models
{
    // Coincide con CitaDto (SalonBelleza.Logica)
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
        public string FechaTexto => FechaCita.ToString("ddd dd MMM yyyy", Texto.Cultura);
        public string DiaNumero => FechaCita.ToString("dd");
        public string MesCorto => FechaCita.ToString("MMM", Texto.Cultura).ToUpperInvariant();
        public string EstadoTexto => EstadosCita.Etiqueta(Estado);
        public string PagoTexto => Pagada ? "Pagada" : "Sin pagar";
        public string ServiciosTexto => Detalles.Count == 0
            ? "Sin servicios"
            : string.Join(" · ", Detalles.Select(d => d.ServicioNombre));
        public int DuracionTotal => Detalles.Sum(d => d.DuracionMinutos);

        // Reglas del backend (CitaService): solo se confirma una Solicitud,
        // no se modifica/cancela una cita Completada o Cancelada, no se paga una Cancelada o ya pagada.
        public bool PuedeConfirmar => Estado == EstadosCita.Solicitud;
        public bool PuedeReprogramar => Estado == EstadosCita.Solicitud || Estado == EstadosCita.Confirmada;
        public bool PuedeCancelar => Estado == EstadosCita.Solicitud || Estado == EstadosCita.Confirmada;
        public bool PuedePagar => !Pagada && Estado != EstadosCita.Cancelada && Estado != EstadosCita.Completada;

        public override string ToString() => $"#{Id} · {ClienteNombre} · {FechaCita:dd/MM} {HoraInicio:HH:mm} · {TotalTexto}";
    }

    public class DetalleCita
    {
        public int ServicioId { get; set; }
        public string ServicioNombre { get; set; } = string.Empty;
        public decimal PrecioAplicado { get; set; }
        public int DuracionMinutos { get; set; }

        public string PrecioTexto => $"L {PrecioAplicado:N2}";
        public string DuracionTexto => $"{DuracionMinutos} min";
    }
}
