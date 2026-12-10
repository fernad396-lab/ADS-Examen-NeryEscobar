using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EspecialidadController : ApiControllerBase
    {
        private readonly IEspecialidadService _especialidadService;

        public EspecialidadController(IEspecialidadService especialidadService)
        {
            _especialidadService = especialidadService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EspecialidadDto>>> GetAll()
        {
            return await EjecutarAsync<List<EspecialidadDto>>(async () =>
            {
                return Ok(await _especialidadService.GetAllAsync());
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EspecialidadDto>> GetById(int id)
        {
            return await EjecutarAsync<EspecialidadDto>(async () =>
            {
                return Ok(await _especialidadService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<EspecialidadDto>> Create(CreateEspecialidadDto dto)
        {
            return await EjecutarAsync<EspecialidadDto>(async () =>
            {
                var especialidad = await _especialidadService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = especialidad.Id }, especialidad);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEspecialidadDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _especialidadService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _especialidadService.DeleteAsync(id);
                return NoContent();
            });
        }

        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _especialidadService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
