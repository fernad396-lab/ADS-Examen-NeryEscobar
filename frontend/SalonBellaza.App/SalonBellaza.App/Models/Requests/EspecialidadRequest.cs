namespace SalonBellaza.App.Models.Requests
{
    // POST -> CreateEspecialidadDto | PUT -> UpdateEspecialidadDto (agrega IsActive)
    public class EspecialidadRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
