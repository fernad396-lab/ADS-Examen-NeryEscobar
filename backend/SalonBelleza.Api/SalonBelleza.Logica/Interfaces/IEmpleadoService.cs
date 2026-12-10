using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IEmpleadoService
    {
        Task<List<EmpleadoDto>> GetAllAsync();
        Task<EmpleadoDto> GetByIdAsync(int id);
        Task<EmpleadoDto> CreateAsync(CreateEmpleadoDto dto);
        Task UpdateAsync(int id, UpdateEmpleadoDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
