using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IClienteService
    {
        Task<List<ClienteDto>> GetAllAsync(string? nombre, string? telefono);
        Task<ClienteDto> GetByIdAsync(int id);
        Task<ClienteDto> CreateAsync(CreateClienteDto dto);
        Task UpdateAsync(int id, UpdateClienteDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
