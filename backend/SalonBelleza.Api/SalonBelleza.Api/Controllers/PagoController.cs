using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ControllerBase
    {
        private readonly IPagoService _pagoService;

        public PagoController(IPagoService pagoService)
        {
            _pagoService = pagoService;
        }

        // GET api/pagos?fecha=2026-12-07  (corte de caja del día)
        [HttpGet]
        public async Task<ActionResult<List<PagoDto>>> GetAll([FromQuery] DateOnly? fecha)
        {
            return Ok(await _pagoService.GetAllAsync(fecha));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PagoDto>> GetById(int id)
        {
            return Ok(await _pagoService.GetByIdAsync(id));
        }

        // Registra el pago y la cita pasa a "Completada"
        [HttpPost]
        public async Task<ActionResult<PagoDto>> Registrar(CreatePagoDto dto)
        {
            var pago = await _pagoService.RegistrarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = pago.Id }, pago);
        }
    }
}
