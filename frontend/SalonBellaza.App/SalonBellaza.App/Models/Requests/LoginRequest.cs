namespace SalonBellaza.App.Models.Requests
{
    // POST api/usuario/login -> LoginDto
    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
