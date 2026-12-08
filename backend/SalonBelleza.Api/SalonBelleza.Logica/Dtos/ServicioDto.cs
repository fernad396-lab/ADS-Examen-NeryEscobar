using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class ServicioDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class CreateServicioDto
    {
        [Required, MaxLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, MaxLength(75)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Range(0.01, 999999, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        [Range(5, 600, ErrorMessage = "La duración debe estar entre 5 y 600 minutos.")]
        public int DuracionMinutos { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")]
        public int CategoriaId { get; set; }
    }

    public class UpdateServicioDto
    {
        [Required, MaxLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required, MaxLength(75)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Descripcion { get; set; }

        [Range(0.01, 999999, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }

        [Range(5, 600, ErrorMessage = "La duración debe estar entre 5 y 600 minutos.")]
        public int DuracionMinutos { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")]
        public int CategoriaId { get; set; }

        public bool IsActive { get; set; }
    }

}
