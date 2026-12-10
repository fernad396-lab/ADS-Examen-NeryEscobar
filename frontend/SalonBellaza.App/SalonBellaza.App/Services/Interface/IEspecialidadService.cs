using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/especialidad
    public interface IEspecialidadService
    {
        Task<List<Especialidad>> GetAllAsync();
        Task<Especialidad> GetByIdAsync(int id);
        Task<Especialidad> CreateAsync(EspecialidadRequest request);
        Task UpdateAsync(int id, EspecialidadRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
