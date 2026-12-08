using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class CategoriaServicioDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class CreateCategoriaServicioDto
    {
        [Required, MaxLength(60)]
        public string Nombre { get; set; } = string.Empty;
    }

    public class UpdateCategoriaServicioDto
    {
        [Required, MaxLength(60)]
        public string Nombre { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }

}
