using SalonBellaza.App.Models;
using SalonBellaza.App.Models.Requests;

namespace SalonBellaza.App.Services.Interface
{
    // api/categoriaservicio
    public interface ICategoriaServicioService
    {
        Task<List<CategoriaServicio>> GetAllAsync();
        Task<CategoriaServicio> GetByIdAsync(int id);
        Task<CategoriaServicio> CreateAsync(CategoriaServicioRequest request);
        Task UpdateAsync(int id, CategoriaServicioRequest request);
        Task DeleteAsync(int id);
        Task EliminarAsync(int id);
    }
}
