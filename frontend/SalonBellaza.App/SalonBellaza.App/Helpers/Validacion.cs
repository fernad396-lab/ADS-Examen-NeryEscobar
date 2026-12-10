using System.Globalization;
using System.Text.RegularExpressions;

namespace SalonBellaza.App.Helpers
{
    // Validaciones de formulario del lado del cliente (las mismas reglas que los DTOs de la API)
    public static partial class Validacion
    {
        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex CorreoRegex();

        [GeneratedRegex(@"^[0-9+\-\s()]{7,20}$")]
        private static partial Regex TelefonoRegex();

        public static bool Vacio(string? texto) => string.IsNullOrWhiteSpace(texto);

        public static bool EsCorreo(string? texto) => !Vacio(texto) && CorreoRegex().IsMatch(texto!.Trim());

        public static bool EsTelefono(string? texto) => !Vacio(texto) && TelefonoRegex().IsMatch(texto!.Trim());

        // Acepta "250", "250.50" y "250,50"
        public static bool TryDecimal(string? texto, out decimal valor)
        {
            valor = 0;
            if (Vacio(texto))
                return false;

            var normalizado = texto!.Trim().Replace(",", ".");
            return decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out valor);
        }

        public static bool TryEntero(string? texto, out int valor)
        {
            valor = 0;
            return !Vacio(texto) && int.TryParse(texto!.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out valor);
        }

        public static string? NuloSiVacio(string? texto) => Vacio(texto) ? null : texto!.Trim();

        // Une la lista de errores en un mensaje legible
        public static string Mensaje(IEnumerable<string> errores) => string.Join("\n", errores.Select(e => "• " + e));
    }
}
