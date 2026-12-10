using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IHorarioService
    {
        Task<List<HorarioDto>> GetAllAsync(int? empleadoId);
        Task<HorarioDto> GetByIdAsync(int id);
        Task<HorarioDto> CreateAsync(CreateHorarioDto dto);
        Task UpdateAsync(int id, UpdateHorarioDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
