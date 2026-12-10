namespace SalonBellaza.App.Models.Requests
{
    // POST -> CreateEmpleadoDto | PUT -> UpdateEmpleadoDto (agrega IsActive)
    public class EmpleadoRequest
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public int EspecialidadId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
