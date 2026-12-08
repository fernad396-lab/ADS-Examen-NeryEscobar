using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }
        public int DuracionMinutos { get; set; }
        public int CategoriaId { get; set; }
        public bool IsActive { get; set; }

        public CategoriaServicio Categoria { get; set; } = null!;
        public ICollection<DetalleCita> DetallesCita { get; set; } = new List<DetalleCita>();
    }
}
