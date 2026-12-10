using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class CategoriaServicioService : ICategoriaServicioService
    {
        private const string Url = "api/categoriaservicio";
        private readonly ApiService _api;

        public CategoriaServicioService(ApiService api)
        {
            _api = api;
        }

        public Task<List<CategoriaServicio>> GetAllAsync() => _api.GetAsync<List<CategoriaServicio>>(Url);

        public Task<CategoriaServicio> GetByIdAsync(int id) => _api.GetAsync<CategoriaServicio>($"{Url}/{id}");

        public Task<CategoriaServicio> CreateAsync(CategoriaServicioRequest request) => _api.PostAsync<CategoriaServicio>(Url, request);

        public Task UpdateAsync(int id, CategoriaServicioRequest request) => _api.PutAsync($"{Url}/{id}", request);

        // Desactivación lógica (IsActive = false) en el backend
        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");

        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)
        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");
    }
}
