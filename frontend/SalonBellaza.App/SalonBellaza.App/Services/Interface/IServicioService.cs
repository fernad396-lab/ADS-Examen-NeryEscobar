using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/servicio
    public interface IServicioService
    {
        Task<List<Servicio>> GetAllAsync(int? categoriaId = null);
        Task<Servicio> GetByIdAsync(int id);
        Task<Servicio> CreateAsync(ServicioRequest request);
        Task UpdateAsync(int id, ServicioRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
