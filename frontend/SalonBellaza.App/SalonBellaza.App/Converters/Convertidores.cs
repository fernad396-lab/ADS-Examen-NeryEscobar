using System.Globalization;
using SalonBellaza.App.Models;

namespace SalonBellaza.App.Converters
{
    // Paleta semántica compartida por los badges (mismos valores que Colors.xaml)
    internal static class PaletaEstados
    {
        public static readonly Color Exito = Color.FromArgb("#4CC38A");
        public static readonly Color ExitoFondo = Color.FromArgb("#1C3A2D");
        public static readonly Color Advertencia = Color.FromArgb("#F2B653");
        public static readonly Color AdvertenciaFondo = Color.FromArgb("#3D3020");
        public static readonly Color Info = Color.FromArgb("#7AA8FF");
        public static readonly Color InfoFondo = Color.FromArgb("#1F2B47");
        public static readonly Color Peligro = Color.FromArgb("#F0707E");
        public static readonly Color PeligroFondo = Color.FromArgb("#43222A");
        public static readonly Color Neutro = Color.FromArgb("#8E8699");
        public static readonly Color NeutroFondo = Color.FromArgb("#2C2833");

        public static bool EsFondo(object? parametro) =>
            string.Equals(parametro?.ToString(), "fondo", StringComparison.OrdinalIgnoreCase);
    }

    // Estado de la cita -> color del badge. ConverterParameter="fondo" devuelve el color de fondo.
    public class EstadoCitaColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var fondo = PaletaEstados.EsFondo(parameter);

            return (value as string) switch
            {
                EstadosCita.Solicitud => fondo ? PaletaEstados.AdvertenciaFondo : PaletaEstados.Advertencia,
                EstadosCita.Confirmada => fondo ? PaletaEstados.InfoFondo : PaletaEstados.Info,
                EstadosCita.Completada => fondo ? PaletaEstados.ExitoFondo : PaletaEstados.Exito,
                EstadosCita.Cancelada => fondo ? PaletaEstados.PeligroFondo : PaletaEstados.Peligro,
                _ => fondo ? PaletaEstados.NeutroFondo : PaletaEstados.Neutro
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    // IsActive -> verde (Activo) o gris (Inactivo). ConverterParameter="fondo" devuelve el fondo.
    public class ActivoColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var activo = value is bool b && b;
            var fondo = PaletaEstados.EsFondo(parameter);

            if (activo)
                return fondo ? PaletaEstados.ExitoFondo : PaletaEstados.Exito;

            return fondo ? PaletaEstados.NeutroFondo : PaletaEstados.Neutro;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    // Pagada -> verde, sin pagar -> ámbar
    public class PagadaColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            var pagada = value is bool b && b;
            var fondo = PaletaEstados.EsFondo(parameter);

            if (pagada)
                return fondo ? PaletaEstados.ExitoFondo : PaletaEstados.Exito;

            return fondo ? PaletaEstados.AdvertenciaFondo : PaletaEstados.Advertencia;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }

    public class InvertirBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value is bool b && b);

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !(value is bool b && b);
    }

    // Título del menú lateral -> glifo decorativo
    public class MenuIconoConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return (value as string) switch
            {
                "Inicio" => "✦",
                "Citas" => "📅",
                "Pagos" => "💳",
                "Clientes" => "👥",
                "Servicios" => "💅",
                "Categorías" => "🏷",
                "Empleados" => "💇",
                "Especialidades" => "🎓",
                "Horarios" => "🕒",
                "Reportes" => "📊",
                "Usuarios" => "🔐",
                "Cerrar sesión" => "⎋",
                _ => "•"
            };
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
