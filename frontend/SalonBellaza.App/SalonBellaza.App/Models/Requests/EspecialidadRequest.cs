using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models.Requests
{
    public class EspecialidadRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
