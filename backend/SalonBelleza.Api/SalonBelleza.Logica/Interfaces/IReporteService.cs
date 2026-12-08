using SalonBelleza.Logica.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBelleza.Logica.Interfaces
{
    public interface IReporteService
    {
        Task<ReporteVentasDto> GetResumenPorEmpleadoAsync(DateOnly desde, DateOnly hasta);
    }
}
