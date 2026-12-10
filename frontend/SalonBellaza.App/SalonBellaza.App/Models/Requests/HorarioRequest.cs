namespace SalonBellaza.App.Models.Requests
{
    // POST api/horario -> CreateHorarioDto
    public class HorarioRequest
    {
        public int EmpleadoId { get; set; }
        public int DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
    }

    // PUT api/horario/{id} -> UpdateHorarioDto (el empleado no cambia)
    public class HorarioUpdateRequest
    {
        public int DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
