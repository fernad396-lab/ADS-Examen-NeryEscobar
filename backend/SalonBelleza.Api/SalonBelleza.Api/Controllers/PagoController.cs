using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoController : ApiControllerBase
    {
        private readonly IPagoService _pagoService;

        public PagoController(IPagoService pagoService)
        {
            _pagoService = pagoService;
        }

        // GET api/pago?fecha=2026-12-07  (corte de caja del día)
        [HttpGet]
        public async Task<ActionResult<List<PagoDto>>> GetAll([FromQuery] DateOnly? fecha)
        {
            return await EjecutarAsync<List<PagoDto>>(async () =>
            {
                return Ok(await _pagoService.GetAllAsync(fecha));
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PagoDto>> GetById(int id)
        {
            return await EjecutarAsync<PagoDto>(async () =>
            {
                return Ok(await _pagoService.GetByIdAsync(id));
            });
        }

        // Registra el pago y la cita pasa a "Completada"
        [HttpPost]
        public async Task<ActionResult<PagoDto>> Registrar(CreatePagoDto dto)
        {
            return await EjecutarAsync<PagoDto>(async () =>
            {
                var pago = await _pagoService.RegistrarAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = pago.Id }, pago);
            });
        }
    }
}
