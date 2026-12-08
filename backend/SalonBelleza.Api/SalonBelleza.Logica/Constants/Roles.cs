using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Constants
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Recepcionista = "Recepcionista";

        public static readonly string[] Todos = { Admin, Recepcionista };
    }
}
