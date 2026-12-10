namespace SalonBellaza.App.Models
{
    // Coincide con PagoDto (SalonBelleza.Logica)
    public class Pago
    {
        public int Id { get; set; }
        public int CitaId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string EmpleadoNombre { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
        public decimal MontoPagado { get; set; }
        public string MetodoPago { get; set; } = string.Empty;

        public string MontoTexto => $"L {MontoPagado:N2}";
        public string FechaTexto => FechaPago.ToString("dd MMM yyyy · HH:mm", Texto.Cultura);
        public string Iniciales => Texto.Iniciales(ClienteNombre);
    }
}
