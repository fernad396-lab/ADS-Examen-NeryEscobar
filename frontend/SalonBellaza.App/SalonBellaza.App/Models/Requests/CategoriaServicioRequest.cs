using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models.Requests
{
    public class CategoriaServicioRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
