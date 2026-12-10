using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IServicioService
    {
        Task<List<ServicioDto>> GetAllAsync(int? categoriaId);
        Task<ServicioDto> GetByIdAsync(int id);
        Task<ServicioDto> CreateAsync(CreateServicioDto dto);
        Task UpdateAsync(int id, UpdateServicioDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
