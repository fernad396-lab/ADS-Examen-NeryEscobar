namespace SalonBellaza.App.Models
{
    // Mismos valores que SalonBelleza.Logica.Constants.EstadosCita
    public static class EstadosCita
    {
        public const string Solicitud = "Solicitud";
        public const string Confirmada = "Confirmada";
        public const string Completada = "Completada";
        public const string Cancelada = "Cancelada";

        public static readonly string[] Todos = { Solicitud, Confirmada, Completada, Cancelada };

        // "Solicitud" se muestra al usuario como "Pendiente"
        public static string Etiqueta(string estado) => estado == Solicitud ? "Pendiente" : estado;
    }

    // Mismos valores que SalonBelleza.Logica.Constants.MetodosPago y Roles
    public static class MetodosPago
    {
        public static readonly string[] Todos = { "Efectivo", "Tarjeta", "Transferencia" };
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Recepcionista = "Recepcionista";

        public static readonly string[] Todos = { Admin, Recepcionista };
    }

    public static class DiasSemana
    {
        // Backend: 1 = Lunes ... 7 = Domingo
        public static readonly string[] Nombres = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

        public static string Nombre(int dia) => dia >= 1 && dia <= 7 ? Nombres[dia - 1] : "?";
    }

    // Opción genérica para filtros con "Todos"
    public class OpcionFiltro
    {
        public string Texto { get; set; } = string.Empty;
        public string? Valor { get; set; }

        public override string ToString() => Texto;
    }
}
