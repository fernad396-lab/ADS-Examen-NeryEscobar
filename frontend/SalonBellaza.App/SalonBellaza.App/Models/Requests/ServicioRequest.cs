namespace SalonBellaza.App.Models.Requests
{
    // POST -> CreateServicioDto | PUT -> UpdateServicioDto (agrega IsActive)
    public class ServicioRequest
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public int CategoriaId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
