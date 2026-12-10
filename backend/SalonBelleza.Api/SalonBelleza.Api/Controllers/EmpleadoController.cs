using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpleadoController : ApiControllerBase
    {
        private readonly IEmpleadoService _empleadoService;

        public EmpleadoController(IEmpleadoService empleadoService)
        {
            _empleadoService = empleadoService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmpleadoDto>>> GetAll()
        {
            return await EjecutarAsync<List<EmpleadoDto>>(async () =>
            {
                return Ok(await _empleadoService.GetAllAsync());
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmpleadoDto>> GetById(int id)
        {
            return await EjecutarAsync<EmpleadoDto>(async () =>
            {
                return Ok(await _empleadoService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<EmpleadoDto>> Create(CreateEmpleadoDto dto)
        {
            return await EjecutarAsync<EmpleadoDto>(async () =>
            {
                var empleado = await _empleadoService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = empleado.Id }, empleado);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateEmpleadoDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _empleadoService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _empleadoService.DeleteAsync(id);
                return NoContent();
            });
        }

        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _empleadoService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
