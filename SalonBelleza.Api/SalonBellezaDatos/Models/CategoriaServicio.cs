using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Models
{
    public class CategoriaServicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
    }
}
