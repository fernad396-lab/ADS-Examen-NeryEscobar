using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class HorarioDto
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public string EmpleadoNombre { get; set; } = string.Empty;
        public int DiaSemana { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateHorarioDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un empleado válido.")]
        public int EmpleadoId { get; set; }

        [Range(1, 7, ErrorMessage = "DiaSemana debe estar entre 1 (Lunes) y 7 (Domingo).")]
        public int DiaSemana { get; set; }

        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
    }

    public class UpdateHorarioDto
    {
        [Range(1, 7, ErrorMessage = "DiaSemana debe estar entre 1 (Lunes) y 7 (Domingo).")]
        public int DiaSemana { get; set; }

        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public bool IsActive { get; set; }
    }

}
