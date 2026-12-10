using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Interfaces;

namespace SalonBelleza.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClienteController : ApiControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClienteDto>>> GetAll([FromQuery] string? nombre, [FromQuery] string? telefono)
        {
            return await EjecutarAsync<List<ClienteDto>>(async () =>
            {
                return Ok(await _clienteService.GetAllAsync(nombre, telefono));
            });
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClienteDto>> GetById(int id)
        {
            return await EjecutarAsync<ClienteDto>(async () =>
            {
                return Ok(await _clienteService.GetByIdAsync(id));
            });
        }

        [HttpPost]
        public async Task<ActionResult<ClienteDto>> Create(CreateClienteDto dto)
        {
            return await EjecutarAsync<ClienteDto>(async () =>
            {
                var cliente = await _clienteService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateClienteDto dto)
        {
            return await EjecutarAsync(async () =>
            {
                await _clienteService.UpdateAsync(id, dto);
                return NoContent();
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _clienteService.DeleteAsync(id);
                return NoContent();
            });
        }

        // Eliminación definitiva (solo si no tiene registros relacionados)
        [HttpDelete("{id:int}/permanente")]
        public async Task<IActionResult> Eliminar(int id)
        {
            return await EjecutarAsync(async () =>
            {
                await _clienteService.EliminarAsync(id);
                return NoContent();
            });
        }
    }
}
