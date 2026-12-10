using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class EspecialidadService : IEspecialidadService
    {
        private const string Url = "api/especialidad";
        private readonly ApiService _api;

        public EspecialidadService(ApiService api)
        {
            _api = api;
        }

        public Task<List<Especialidad>> GetAllAsync() => _api.GetAsync<List<Especialidad>>(Url);

        public Task<Especialidad> GetByIdAsync(int id) => _api.GetAsync<Especialidad>($"{Url}/{id}");

        public Task<Especialidad> CreateAsync(EspecialidadRequest request) => _api.PostAsync<Especialidad>(Url, request);

        public Task UpdateAsync(int id, EspecialidadRequest request) => _api.PutAsync($"{Url}/{id}", request);

        // Desactivación lógica (IsActive = false) en el backend
        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");

        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)
        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");
    }
}
