using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class ServicioService : IServicioService
    {
        private const string Url = "api/servicio";
        private readonly ApiService _api;

        public ServicioService(ApiService api)
        {
            _api = api;
        }

        // GET api/servicio?categoriaId=1
        public Task<List<Servicio>> GetAllAsync(int? categoriaId = null)
            => _api.GetAsync<List<Servicio>>(ApiService.ConFiltros(Url, ("categoriaId", categoriaId)));

        public Task<Servicio> GetByIdAsync(int id) => _api.GetAsync<Servicio>($"{Url}/{id}");

        public Task<Servicio> CreateAsync(ServicioRequest request) => _api.PostAsync<Servicio>(Url, request);

        public Task UpdateAsync(int id, ServicioRequest request) => _api.PutAsync($"{Url}/{id}", request);

        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");


        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)

        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");
    }
}
