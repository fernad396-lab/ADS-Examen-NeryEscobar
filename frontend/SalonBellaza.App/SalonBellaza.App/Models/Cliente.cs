namespace SalonBellaza.App.Models
{
    // Coincide con ClienteDto (SalonBelleza.Logica)
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string Iniciales => Texto.Iniciales(Nombre);
        public string CorreoTexto => string.IsNullOrWhiteSpace(Correo) ? "Sin correo" : Correo;
        public string RegistroTexto => $"Cliente desde {FechaRegistro.ToString("MMM yyyy", Texto.Cultura)}";

        public override string ToString() => $"{Nombre} · {Telefono}";
    }
}
