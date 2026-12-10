using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;
using SalonBellaza.App.Services.Interface;

namespace SalonBellaza.App.Services
{
    public class PagoService : IPagoService
    {
        private const string Url = "api/pago";
        private readonly ApiService _api;

        public PagoService(ApiService api)
        {
            _api = api;
        }

        // GET api/pago?fecha=yyyy-MM-dd (corte de caja del día)
        public Task<List<Pago>> GetAllAsync(DateOnly? fecha = null)
            => _api.GetAsync<List<Pago>>(ApiService.ConFiltros(Url, ("fecha", fecha)));

        public Task<Pago> GetByIdAsync(int id) => _api.GetAsync<Pago>($"{Url}/{id}");

        public Task<Pago> RegistrarAsync(PagoRequest request) => _api.PostAsync<Pago>(Url, request);
    }
}
