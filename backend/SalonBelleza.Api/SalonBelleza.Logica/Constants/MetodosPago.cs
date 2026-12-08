using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Constants
{
    public static class MetodosPago
    {
        public const string Efectivo = "Efectivo";
        public const string Tarjeta = "Tarjeta";
        public const string Transferencia = "Transferencia";

        public static readonly string[] Todos = { Efectivo, Tarjeta, Transferencia };
    }
}
