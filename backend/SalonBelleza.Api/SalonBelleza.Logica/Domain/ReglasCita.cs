using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Domain
{
    public static class ReglasCita
    {
        // Convierte la fecha a nuestro formato: 1 = Lunes ... 7 = Domingo
        // (en .NET DayOfWeek.Sunday vale 0, por eso se corrige)
        public static int ObtenerDiaSemana(DateOnly fecha)
        {
            return fecha.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)fecha.DayOfWeek;
        }
    }
}
