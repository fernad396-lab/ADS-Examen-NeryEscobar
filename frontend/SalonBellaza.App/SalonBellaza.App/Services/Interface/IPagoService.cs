using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/pago
    public interface IPagoService
    {
        Task<List<Pago>> GetAllAsync(DateOnly? fecha = null);
        Task<Pago> GetByIdAsync(int id);
        Task<Pago> RegistrarAsync(PagoRequest request);   // La cita pasa a "Completada"
    }
}
