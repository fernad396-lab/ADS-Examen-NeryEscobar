using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class HorarioService : IHorarioService
    {
        private const string Url = "api/horario";
        private readonly ApiService _api;

        public HorarioService(ApiService api)
        {
            _api = api;
        }

        // GET api/horario?empleadoId=1
        public Task<List<Horario>> GetAllAsync(int? empleadoId = null)
            => _api.GetAsync<List<Horario>>(ApiService.ConFiltros(Url, ("empleadoId", empleadoId)));

        public Task<Horario> GetByIdAsync(int id) => _api.GetAsync<Horario>($"{Url}/{id}");

        public Task<Horario> CreateAsync(HorarioRequest request) => _api.PostAsync<Horario>(Url, request);

        public Task UpdateAsync(int id, HorarioUpdateRequest request) => _api.PutAsync($"{Url}/{id}", request);

        public Task DeleteAsync(int id) => _api.DeleteAsync($"{Url}/{id}");


        // DELETE {Url}/{id}/permanente: eliminación definitiva (solo si no tiene registros relacionados)

        public Task EliminarAsync(int id) => _api.DeleteAsync($"{Url}/{id}/permanente");
    }
}
