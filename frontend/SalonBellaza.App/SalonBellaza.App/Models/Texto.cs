using System.Globalization;

namespace SalonBellaza.App.Models
{
    // Utilidades de formato compartidas por los modelos
    public static class Texto
    {
        public static readonly CultureInfo Cultura = CrearCultura();

        // Español de Honduras (moneda Lempira); si el sistema no la tiene, español genérico
        private static CultureInfo CrearCultura()
        {
            try
            {
                return new CultureInfo("es-HN");
            }
            catch (CultureNotFoundException)
            {
                return new CultureInfo("es");
            }
        }

        public static string Iniciales(string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "?";

            var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var iniciales = partes.Length >= 2
                ? $"{partes[0][0]}{partes[1][0]}"
                : partes[0].Substring(0, Math.Min(2, partes[0].Length));

            return iniciales.ToUpperInvariant();
        }
    }
}
