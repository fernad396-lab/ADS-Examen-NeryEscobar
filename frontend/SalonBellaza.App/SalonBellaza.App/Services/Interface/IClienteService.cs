using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/cliente
    public interface IClienteService
    {
        Task<List<Cliente>> GetAllAsync(string? nombre = null, string? telefono = null);
        Task<Cliente> GetByIdAsync(int id);
        Task<Cliente> CreateAsync(ClienteRequest request);
        Task UpdateAsync(int id, ClienteRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
