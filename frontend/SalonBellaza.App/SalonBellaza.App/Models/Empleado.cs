namespace SalonBellaza.App.Models
{
    // Coincide con EmpleadoDto (SalonBelleza.Logica)
    public class Empleado
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public int EspecialidadId { get; set; }
        public string EspecialidadNombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string Iniciales => Texto.Iniciales(Nombre);
        public string TelefonoTexto => string.IsNullOrWhiteSpace(Telefono) ? "Sin teléfono" : Telefono;

        public override string ToString() => Nombre;
    }
}
