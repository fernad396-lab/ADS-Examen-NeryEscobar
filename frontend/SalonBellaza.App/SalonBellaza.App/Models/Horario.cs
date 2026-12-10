namespace SalonBellaza.App.Models
{
    // Coincide con HorarioDto (SalonBelleza.Logica)
    public class Horario
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public int DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool IsActive { get; set; }

        public string DiaTexto => DiasSemana.Nombre(DiaSemana);
        public string DiaCorto => DiaTexto.Length >= 3 ? DiaTexto.Substring(0, 3).ToUpperInvariant() : DiaTexto;
        public string RangoTexto => $"{HoraInicio:HH:mm} - {HoraFin:HH:mm}";
        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
        public string HorasTexto => $"{(HoraFin - HoraInicio).TotalHours:0.#} h de trabajo";
    }
}
