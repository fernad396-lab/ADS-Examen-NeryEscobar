using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/horario
    public interface IHorarioService
    {
        Task<List<Horario>> GetAllAsync(int? empleadoId = null);
        Task<Horario> GetByIdAsync(int id);
        Task<Horario> CreateAsync(HorarioRequest request);
        Task UpdateAsync(int id, HorarioUpdateRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
