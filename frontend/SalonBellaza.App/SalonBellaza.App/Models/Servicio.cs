namespace SalonBellaza.App.Models
{
    // Coincide con ServicioDto (SalonBelleza.Logica)
    public class Servicio
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string PrecioTexto => $"L {Precio:N2}";
        public string DuracionTexto => $"{DuracionMinutos} min";
        public string DescripcionTexto => string.IsNullOrWhiteSpace(Descripcion) ? "Sin descripción" : Descripcion;

        public override string ToString() => $"{Nombre} ({PrecioTexto})";
    }
}
