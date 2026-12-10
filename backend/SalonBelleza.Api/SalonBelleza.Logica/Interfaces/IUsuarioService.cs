using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IUsuarioService
    {
        Task<List<UsuarioDto>> GetAllAsync();
        Task<UsuarioDto> GetByIdAsync(int id);
        Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto);
        Task UpdateAsync(int id, UpdateUsuarioDto dto);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
        Task<UsuarioDto> LoginAsync(LoginDto dto);
    }
}
