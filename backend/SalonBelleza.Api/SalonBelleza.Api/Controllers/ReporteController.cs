using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteController : ControllerBase
    {
        private readonly IReporteService _reporteService;

        public ReporteController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("ventas-por-empleado")]
        public async Task<ActionResult<ReporteVentasDto>> VentasPorEmpleado(
            [FromQuery] DateOnly desde,
            [FromQuery] DateOnly hasta)
        {
            return Ok(await _reporteService.GetResumenPorEmpleadoAsync(desde, hasta));
        }
    }
}
