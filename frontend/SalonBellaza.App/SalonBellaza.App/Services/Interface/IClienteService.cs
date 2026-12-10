using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellaza.App.Services.Interface
{
    public interface IClienteService
    {
        Task<List<Cliente>> GetAllAsync(string? nombre, string? telefono);
        Task<Cliente> GetByIdAsync(int id);
        Task<Cliente> CreateAsync(ClienteRequest request);
        Task UpdateAsync(int id, ClienteRequest request);
        Task DeleteAsync(int id);
    }
}
