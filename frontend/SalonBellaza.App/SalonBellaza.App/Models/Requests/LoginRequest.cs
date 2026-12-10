using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Models.Requests
{
    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
