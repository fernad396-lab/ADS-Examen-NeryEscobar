using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/empleado
    public interface IEmpleadoService
    {
        Task<List<Empleado>> GetAllAsync();
        Task<Empleado> GetByIdAsync(int id);
        Task<Empleado> CreateAsync(EmpleadoRequest request);
        Task UpdateAsync(int id, EmpleadoRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
