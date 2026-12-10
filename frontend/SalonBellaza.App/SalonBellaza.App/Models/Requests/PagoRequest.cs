using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models.Requests
{
    public class PagoRequest
    {
        public int CitaId { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
    }
}
