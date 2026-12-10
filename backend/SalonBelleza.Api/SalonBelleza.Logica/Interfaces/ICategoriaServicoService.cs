using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface ICategoriaServicioService
    {
        Task<List<CategoriaServicioDto>> GetAllAsync();
        Task<CategoriaServicioDto> GetByIdAsync(int id);
        Task<CategoriaServicioDto> CreateAsync(CreateCategoriaServicioDto dto);
        Task UpdateAsync(int id, UpdateCategoriaServicioDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
