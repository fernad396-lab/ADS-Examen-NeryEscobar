namespace SalonBellaza.App.Models.Requests
{
    // POST api/cita -> CreateCitaDto
    public class CitaRequest
    {
        public int ClienteId { get; set; }
        public int EmpleadoId { get; set; }
        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public List<int> ServicioIds { get; set; } = new List<int>();
    }

    // PUT api/cita/{id} -> UpdateCitaDto (reprogramar: el cliente no cambia)
    public class CitaUpdateRequest
    {
        public int EmpleadoId { get; set; }
        public DateOnly FechaCita { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public List<int> ServicioIds { get; set; } = new List<int>();
    }
}
