using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class UsuarioService : IUsuarioService
    {
        private const string Url = "api/usuario";
        private readonly ApiService _api;

        public UsuarioService(ApiService api)
        {
            _api = api;
        }

        public Task<List<Usuario>> GetAllAsync() => _api.GetAsync<List<Usuario>>(Url);

        public Task<Usuario> GetByIdAsync(int id) => _api.GetAsync<Usuario>($"{Url}/{id}");

        public Task<Usuario> CreateAsync(UsuarioRequest request) => _api.PostAsync<Usuario>(Url, request);

        public Task UpdateAsync(int id, UsuarioUpdateRequest request) => _api.PutAsync($"{Url}/{id}", request);

        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");


        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)

        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");

        public Task<Usuario> LoginAsync(LoginRequest request) => _api.PostAsync<Usuario>($"{Url}/login", request);
    }
}
