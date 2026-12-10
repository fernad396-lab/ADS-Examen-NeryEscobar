using SalonBellaza.App.Models;

namespace SalonBellaza.App.Services.Interface
{
    // api/reporte
    public interface IReporteService
    {
        // GET api/reporte/ventas-por-empleado?desde=yyyy-MM-dd&hasta=yyyy-MM-dd
        Task<ReporteVentas> GetVentasPorEmpleadoAsync(DateOnly desde, DateOnly hasta);
    }
}
