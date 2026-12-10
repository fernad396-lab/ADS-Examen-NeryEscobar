using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitaController : ApiControllerBase
    {
        private readonly ICitaService _citaService;

        public CitaController(ICitaService citaService)
        {
            _citaService = citaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CitaDto>>> GetAll(
            [FromQuery] DateOnly? fecha,
            [FromQuery] string? estado,
            [FromQuery] int? empleadoId)
        {
            return await EjecutarAsync<List<CitaDto>>(async () =>
            {
                return Ok(await _citaService.GetAllAsync(fecha, estado, empleadoId));
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CitaDto>> GetById(int id)
        {
            return await EjecutarAsync<CitaDto>(async () =>
            {
                return Ok(await _citaService.GetByIdAsync(id));
            });
        }

        // Crea la cita (maestro) con sus servicios (detalle)
        [HttpPost]
        public async Task<ActionResult<CitaDto>> Create(CreateCitaDto dto)
        {
            return await EjecutarAsync<CitaDto>(async () =>
            {
                var cita = await _citaService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = cita.Id }, cita);
            });
        }

        // Reprogramar: devuelve la cita recalculada
        [HttpPut("{id:int}")]
        public async Task<ActionResult<CitaDto>> Update(int id, UpdateCitaDto dto)
        {
            return await EjecutarAsync<CitaDto>(async () =>
            {
                return Ok(await _citaService.UpdateAsync(id, dto));
            });
        }

        [HttpPatch("{id:int}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _citaService.ConfirmarAsync(id);
                return NoContent();
            });
        }

        [HttpPatch("{id:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _citaService.CancelarAsync(id);
                return NoContent();
            });
        }
    }
}
