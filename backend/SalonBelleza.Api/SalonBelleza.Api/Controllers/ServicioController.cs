using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicioController : ApiControllerBase
    {
        private readonly IServicioService _servicioService;

        public ServicioController(IServicioService servicioService)
        {
            _servicioService = servicioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ServicioDto>>> GetAll([FromQuery] int? categoriaId)
        {
            return await EjecutarAsync<List<ServicioDto>>(async () =>
            {
                return Ok(await _servicioService.GetAllAsync(categoriaId));
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServicioDto>> GetById(int id)
        {
            return await EjecutarAsync<ServicioDto>(async () =>
            {
                return Ok(await _servicioService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<ServicioDto>> Create(CreateServicioDto dto)
        {
            return await EjecutarAsync<ServicioDto>(async () =>
            {
                var servicio = await _servicioService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = servicio.Id }, servicio);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateServicioDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _servicioService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _servicioService.DeleteAsync(id);
                return NoContent();
            });
        }

        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _servicioService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
