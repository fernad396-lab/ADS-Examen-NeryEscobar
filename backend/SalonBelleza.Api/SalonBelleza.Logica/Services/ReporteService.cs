using SalonBelleza.Logica.Constants;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Exceptions;
using SalonBelleza.Logica.Interfaces;
using SalonBellezaDatos;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SalonBelleza.Logica.Services
{
    public class ReporteService : IReporteService
    {
        private readonly AppDbContext _context;

        public ReporteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ReporteVentasDto> GetResumenPorEmpleadoAsync(DateOnly desde, DateOnly hasta)
        {
            if (desde > hasta)
                throw new BusinessException("La fecha 'desde' no puede ser mayor que la fecha 'hasta'.");

            var empleados = await _context.Empleado
                .AsNoTracking()
                .Select(e => new ResumenEmpleadoDto
                {
                    EmpleadoId = e.Id,
                    Codigo = e.Codigo,
                    Nombre = e.Nombre,
                    Especialidad = e.Especialidad.Nombre,

                    TotalCitas = e.Citas.Count(c => c.FechaCita >= desde && c.FechaCita <= hasta),

                    CitasCompletadas = e.Citas.Count(c => c.FechaCita >= desde && c.FechaCita <= hasta
                        && c.Estado == EstadosCita.Completada),

                    CitasCanceladas = e.Citas.Count(c => c.FechaCita >= desde && c.FechaCita <= hasta
                        && c.Estado == EstadosCita.Cancelada),

                    CitasPendientes = e.Citas.Count(c => c.FechaCita >= desde && c.FechaCita <= hasta
                        && (c.Estado == EstadosCita.Solicitud || c.Estado == EstadosCita.Confirmada)),

                    ServiciosRealizados = e.Citas
                        .Where(c => c.FechaCita >= desde && c.FechaCita <= hasta && c.Estado == EstadosCita.Completada)
                        .Sum(c => c.Detalles.Count()),

                    TotalIngresos = e.Citas
                        .Where(c => c.FechaCita >= desde && c.FechaCita <= hasta && c.Pago != null)
                        .Sum(c => c.Pago!.MontoPagado)
                })
                .OrderByDescending(x => x.TotalIngresos)
                .ToListAsync();

            return new ReporteVentasDto
            {
                Desde = desde,
                Hasta = hasta,
                TotalCitas = empleados.Sum(x => x.TotalCitas),
                TotalCitasCompletadas = empleados.Sum(x => x.CitasCompletadas),
                TotalIngresos = empleados.Sum(x => x.TotalIngresos),
                Empleados = empleados
            };
        }
    }

}
