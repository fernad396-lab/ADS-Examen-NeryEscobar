using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class EspecialidadDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateEspecialidadDto
    {
        [Required, MaxLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }
    }

    public class UpdateEspecialidadDto
    {
        [Required, MaxLength(60)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        public bool IsActive { get; set; }
    }

}
