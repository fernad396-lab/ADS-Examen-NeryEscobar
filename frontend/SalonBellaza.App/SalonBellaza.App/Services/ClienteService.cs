using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class ClienteService : IClienteService
    {
        private const string Url = "api/cliente";
        private readonly ApiService _api;

        public ClienteService(ApiService api)
        {
            _api = api;
        }

        // GET api/cliente?nombre=...&telefono=...
        public Task<List<Cliente>> GetAllAsync(string? nombre = null, string? telefono = null)
            => _api.GetAsync<List<Cliente>>(ApiService.ConFiltros(Url, ("nombre", nombre), ("telefono", telefono)));

        public Task<Cliente> GetByIdAsync(int id) => _api.GetAsync<Cliente>($"{Url}/{id}");

        public Task<Cliente> CreateAsync(ClienteRequest request) => _api.PostAsync<Cliente>(Url, request);

        public Task UpdateAsync(int id, ClienteRequest request) => _api.PutAsync($"{Url}/{id}", request);

        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");


        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)

        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");
    }
}
