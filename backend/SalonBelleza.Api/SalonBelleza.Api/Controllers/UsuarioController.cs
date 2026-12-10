using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ApiControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UsuarioDto>>> GetAll()
        {
            return await EjecutarAsync<List<UsuarioDto>>(async () =>
            {
                return Ok(await _usuarioService.GetAllAsync());
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UsuarioDto>> GetById(int id)
        {
            return await EjecutarAsync<UsuarioDto>(async () =>
            {
                return Ok(await _usuarioService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioDto>> Create(CreateUsuarioDto dto)
        {
            return await EjecutarAsync<UsuarioDto>(async () =>
            {
                var usuario = await _usuarioService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, usuario);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateUsuarioDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _usuarioService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _usuarioService.DeleteAsync(id);
                return NoContent();
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<UsuarioDto>> Login(LoginDto dto)
        {
            return await EjecutarAsync<UsuarioDto>(async () =>
            {
                return Ok(await _usuarioService.LoginAsync(dto));
            });
        }

        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _usuarioService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
