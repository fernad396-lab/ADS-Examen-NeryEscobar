using SalonBellaza.App.Models;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class ReporteService : IReporteService
    {
        private const string Url = "api/reporte";
        private readonly ApiService _api;

        public ReporteService(ApiService api)
        {
            _api = api;
        }

        public Task<ReporteVentas> GetVentasPorEmpleadoAsync(DateOnly desde, DateOnly hasta)
            => _api.GetAsync<ReporteVentas>(ApiService.ConFiltros($"{Url}/ventas-por-empleado", ("desde", desde), ("hasta", hasta)));
    }
}
