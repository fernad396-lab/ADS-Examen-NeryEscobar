namespace SalonBellaza.App.Models
{
    // Coincide con EspecialidadDto (SalonBelleza.Logica)
    public class Especialidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string Iniciales => Texto.Iniciales(Nombre);
        public string DescripcionTexto => string.IsNullOrWhiteSpace(Descripcion) ? "Sin descripción" : Descripcion;

        public override string ToString() => Nombre;
    }
}
