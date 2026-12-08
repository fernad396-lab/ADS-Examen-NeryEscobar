using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitaController : ControllerBase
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
            return Ok(await _citaService.GetAllAsync(fecha, estado, empleadoId));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CitaDto>> GetById(int id)
        {
            return Ok(await _citaService.GetByIdAsync(id));
        }

        // Crea la cita (maestro) con sus servicios (detalle)
        [HttpPost]
        public async Task<ActionResult<CitaDto>> Create(CreateCitaDto dto)
        {
            var cita = await _citaService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = cita.Id }, cita);
        }

        // Reprogramar: devuelve la cita recalculada
        [HttpPut("{id:int}")]
        public async Task<ActionResult<CitaDto>> Update(int id, UpdateCitaDto dto)
        {
            return Ok(await _citaService.UpdateAsync(id, dto));
        }

        [HttpPatch("{id:int}/confirmar")]
        public async Task<IActionResult> Confirmar(int id)
        {
            await _citaService.ConfirmarAsync(id);
            return NoContent();
        }

        [HttpPatch("{id:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int id)
        {
            await _citaService.CancelarAsync(id);
            return NoContent();
        }
    }
}
