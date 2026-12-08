using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Constants
{
    public static class EstadosCita
    {
        public const string Solicitud = "Solicitud";
        public const string Confirmada = "Confirmada";
        public const string Completada = "Completada";
        public const string Cancelada = "Cancelada";

        public static readonly string[] Todos = { Solicitud, Confirmada, Completada, Cancelada };
    }
}
