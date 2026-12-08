using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class ReporteVentasDto
    {
        public DateOnly Desde { get; set; }
        public DateOnly Hasta { get; set; }
        public int TotalCitas { get; set; }
        public int TotalCitasCompletadas { get; set; }
        public decimal TotalIngresos { get; set; }
        public List<ResumenEmpleadoDto> Empleados { get; set; } = new List<ResumenEmpleadoDto>();
    }

    public class ResumenEmpleadoDto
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
    }

}
