using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/usuario
    public interface IUsuarioService
    {
        Task<List<Usuario>> GetAllAsync();
        Task<Usuario> GetByIdAsync(int id);
        Task<Usuario> CreateAsync(UsuarioRequest request);
        Task UpdateAsync(int id, UsuarioUpdateRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
        Task<Usuario> LoginAsync(LoginRequest request);
    }
}
