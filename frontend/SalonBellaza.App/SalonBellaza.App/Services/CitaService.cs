using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class CitaService : ICitaService
    {
        private const string Url = "api/cita";
        private readonly ApiService _api;

        public CitaService(ApiService api)
        {
            _api = api;
        }

        // GET api/cita?fecha=yyyy-MM-dd&estado=Confirmada&empleadoId=1
        public Task<List<Cita>> GetAllAsync(DateOnly? fecha = null, string? estado = null, int? empleadoId = null)
            => _api.GetAsync<List<Cita>>(ApiService.ConFiltros(Url, ("fecha", fecha), ("estado", estado), ("empleadoId", empleadoId)));

        public Task<Cita> GetByIdAsync(int id) => _api.GetAsync<Cita>($"{Url}/{id}");

        public Task<Cita> CreateAsync(CitaRequest request) => _api.PostAsync<Cita>(Url, request);

        // PUT api/cita/{id}: reprograma y devuelve la cita recalculada
        public Task<Cita> UpdateAsync(int id, CitaUpdateRequest request) => _api.PutAsync<Cita>($"{Url}/{id}", request);

        public Task ConfirmarAsync(int id) => _api.PatchAsync($"{Url}/{id}/confirmar");

        public Task CancelarAsync(int id) => _api.PatchAsync($"{Url}/{id}/cancelar");
    }
}
