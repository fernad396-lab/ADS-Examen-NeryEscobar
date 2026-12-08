using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IPagoService
    {
        Task<List<PagoDto>> GetAllAsync(DateOnly? fecha);
        Task<PagoDto> GetByIdAsync(int id);
        Task<PagoDto> RegistrarAsync(CreatePagoDto dto);
    }
}
