using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface ICitaService
    {
        Task<List<CitaDto>> GetAllAsync(DateOnly? fecha, string? estado, int? empleadoId);
        Task<CitaDto> GetByIdAsync(int id);
        Task<CitaDto> CreateAsync(CreateCitaDto dto);
        Task<CitaDto> UpdateAsync(int id, UpdateCitaDto dto);
        Task ConfirmarAsync(int id);
        Task CancelarAsync(int id);
    }
}
