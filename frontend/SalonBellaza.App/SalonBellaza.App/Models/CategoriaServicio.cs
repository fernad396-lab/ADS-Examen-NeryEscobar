using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models
{
    public class CategoriaServicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool IsActive { get; set; }

        public string EstadoTexto => IsActive ? "Activo" : "Inactivo";
    }
}
