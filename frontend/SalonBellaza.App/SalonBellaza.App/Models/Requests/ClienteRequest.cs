namespace SalonBellaza.App.Models.Requests
{
    // POST -> CreateClienteDto | PUT -> UpdateClienteDto (agrega IsActive)
    public class ClienteRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
