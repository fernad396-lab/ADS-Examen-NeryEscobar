using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HorarioController : ApiControllerBase
    {
        private readonly IHorarioService _horarioService;

        public HorarioController(IHorarioService horarioService)
        {
            _horarioService = horarioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<HorarioDto>>> GetAll([FromQuery] int? empleadoId)
        {
            return await EjecutarAsync<List<HorarioDto>>(async () =>
            {
                return Ok(await _horarioService.GetAllAsync(empleadoId));
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<HorarioDto>> GetById(int id)
        {
            return await EjecutarAsync<HorarioDto>(async () =>
            {
                return Ok(await _horarioService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<HorarioDto>> Create(CreateHorarioDto dto)
        {
            return await EjecutarAsync<HorarioDto>(async () =>
            {
                var horario = await _horarioService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = horario.Id }, horario);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateHorarioDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _horarioService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _horarioService.DeleteAsync(id);
                return NoContent();
            });
        }


        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _horarioService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
