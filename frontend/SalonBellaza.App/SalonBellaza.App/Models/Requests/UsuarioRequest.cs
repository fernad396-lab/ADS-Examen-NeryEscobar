namespace SalonBellaza.App.Models.Requests
{
    // POST api/usuario -> CreateUsuarioDto (crear cuenta)
    public class UsuarioRequest
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }

    // PUT api/usuario/{id} -> UpdateUsuarioDto
    public class UsuarioUpdateRequest
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public string? NuevaPassword { get; set; }
    }
}
