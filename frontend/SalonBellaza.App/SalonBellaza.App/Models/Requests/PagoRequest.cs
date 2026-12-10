namespace SalonBellaza.App.Models.Requests
{
    // POST api/pago -> CreatePagoDto
    public class PagoRequest
    {
        public int CitaId { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
    }
}
