using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IEspecialidadService
    {
        Task<List<EspecialidadDto>> GetAllAsync();
        Task<EspecialidadDto> GetByIdAsync(int id);
        Task<EspecialidadDto> CreateAsync(CreateEspecialidadDto dto);
        Task UpdateAsync(int id, UpdateEspecialidadDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
