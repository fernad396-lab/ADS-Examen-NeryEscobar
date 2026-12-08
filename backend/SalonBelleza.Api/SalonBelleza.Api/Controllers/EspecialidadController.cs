using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EspecialidadController : ControllerBase
    {
        private readonly IEspecialidadService _especialidadService;

        public EspecialidadController(IEspecialidadService especialidadService)
        {
            _especialidadService = especialidadService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EspecialidadDto>>> GetAll()
        {
            return Ok(await _especialidadService.GetAllAsync());
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EspecialidadDto>> GetById(int id)
        {
            return Ok(await _especialidadService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<ActionResult<EspecialidadDto>> Create(CreateEspecialidadDto dto)
        {
            var especialidad = await _especialidadService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = especialidad.Id }, especialidad);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEspecialidadDto dto)
        {
            await _especialidadService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _especialidadService.DeleteAsync(id);
            return NoContent();
        }
    }
}
