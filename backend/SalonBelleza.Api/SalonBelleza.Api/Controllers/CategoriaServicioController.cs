using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaServicioController : ApiControllerBase
    {
        private readonly ICategoriaServicioService _categoriaService;

        public CategoriaServicioController(ICategoriaServicioService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoriaServicioDto>>> GetAll()
        {
            return await EjecutarAsync<List<CategoriaServicioDto>>(async () =>
            {
                return Ok(await _categoriaService.GetAllAsync());
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoriaServicioDto>> GetById(int id)
        {
            return await EjecutarAsync<CategoriaServicioDto>(async () =>
            {
                return Ok(await _categoriaService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaServicioDto>> Create(CreateCategoriaServicioDto dto)
        {
            return await EjecutarAsync<CategoriaServicioDto>(async () =>
            {
                var categoria = await _categoriaService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = categoria.Id }, categoria);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCategoriaServicioDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _categoriaService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _categoriaService.DeleteAsync(id);
                return NoContent();
            });
        }

        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _categoriaService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
