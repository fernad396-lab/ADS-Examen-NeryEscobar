using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models.Requests
{
    public class EmpleadoRequest
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public int EspecialidadId { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
