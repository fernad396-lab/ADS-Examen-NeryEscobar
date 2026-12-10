namespace SalonBellaza.App.Models
{
    // Coincide con UsuarioDto (SalonBelleza.Logica)
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string Iniciales => Texto.Iniciales(NombreCompleto);
    }
}
