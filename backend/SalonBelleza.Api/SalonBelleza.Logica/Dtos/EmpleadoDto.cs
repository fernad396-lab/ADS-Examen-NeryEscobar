using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class EmpleadoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public int EspecialidadId { get; set; }
        public string EspecialidadNombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class CreateEmpleadoDto
    {
        [Required, MaxLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una especialidad válida.")]
        public int EspecialidadId { get; set; }
    }

    public class UpdateEmpleadoDto
    {
        [Required, MaxLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una especialidad válida.")]
        public int EspecialidadId { get; set; }

        public bool IsActive { get; set; }
    }

}
