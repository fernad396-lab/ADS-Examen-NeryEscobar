namespace SalonBellaza.App.Models.Requests
{
    // POST -> CreateCategoriaServicioDto (Nombre) | PUT -> UpdateCategoriaServicioDto (Nombre, IsActive)
    public class CategoriaServicioRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
