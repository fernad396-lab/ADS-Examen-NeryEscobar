namespace SalonBellaza.App.Models
{
    // Coincide con ReporteVentasDto (SalonBelleza.Logica)
    public class ReporteVentas
    {
        public DateOnly Desde { get; set; }
        public DateOnly Hasta { get; set; }
        public int TotalCitas { get; set; }
        public int TotalCitasCompletadas { get; set; }
        public decimal TotalIngresos { get; set; }
        public List<ResumenEmpleado> Empleados { get; set; } = new List<ResumenEmpleado>();
    }

    // Coincide con ResumenEmpleadoDto (SalonBelleza.Logica)
    public class ResumenEmpleado
    {
        public int EmpleadoId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
        public int TotalCitas { get; set; }
        public int CitasCompletadas { get; set; }
        public int CitasCanceladas { get; set; }
        public int CitasPendientes { get; set; }
        public int ServiciosRealizados { get; set; }
        public decimal TotalIngresos { get; set; }

        public string IngresosTexto => $"L {TotalIngresos:N2}";
        public string Iniciales => Texto.Iniciales(Nombre);

        // Proporción de ingresos frente al mejor empleado (lo calcula el ViewModel para la barra)
        public double Proporcion { get; set; }
        public int Posicion { get; set; }
        public string PosicionTexto => $"#{Posicion}";
    }
}
