namespace SalonBellaza.App.Models
{
    // Coincide con CategoriaServicioDto (SalonBelleza.Logica)
    public class CategoriaServicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string Iniciales => Texto.Iniciales(Nombre);

        // El Picker muestra ToString() cuando no se define ItemDisplayBinding
        public override string ToString() => Nombre;
    }
}
