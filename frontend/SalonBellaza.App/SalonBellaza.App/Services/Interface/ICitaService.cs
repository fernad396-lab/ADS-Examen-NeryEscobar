using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/cita
    public interface ICitaService
    {
        Task<List<Cita>> GetAllAsync(DateOnly? fecha = null, string? estado = null, int? empleadoId = null);
        Task<Cita> GetByIdAsync(int id);
        Task<Cita> CreateAsync(CitaRequest request);
        Task<Cita> UpdateAsync(int id, CitaUpdateRequest request);   // Reprogramar
        Task ConfirmarAsync(int id);                                 // PATCH api/cita/{id}/confirmar
        Task CancelarAsync(int id);                                  // PATCH api/cita/{id}/cancelar
    }
}
