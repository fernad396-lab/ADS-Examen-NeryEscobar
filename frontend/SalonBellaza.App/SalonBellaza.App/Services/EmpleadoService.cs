using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class EmpleadoService : IEmpleadoService
    {
        private const string Url = "api/empleado";
        private readonly ApiService _api;

        public EmpleadoService(ApiService api)
        {
            _api = api;
        }

        public Task<List<Empleado>> GetAllAsync() => _api.GetAsync<List<Empleado>>(Url);

        public Task<Empleado> GetByIdAsync(int id) => _api.GetAsync<Empleado>($"{Url}/{id}");

        public Task<Empleado> CreateAsync(EmpleadoRequest request) => _api.PostAsync<Empleado>(Url, request);

        public Task UpdateAsync(int id, EmpleadoRequest request) => _api.PutAsync($"{Url}/{id}", request);

        // Desactivación lógica (IsActive = false) en el backend
        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");

        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)
        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");
    }
}
