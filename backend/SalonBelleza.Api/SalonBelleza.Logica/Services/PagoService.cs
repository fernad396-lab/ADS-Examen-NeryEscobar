using SalonBelleza.Logica.Constants;
using SalonBelleza.Logica.Dtos;
using SalonBelleza.Logica.Exceptions;
using SalonBelleza.Logica.Interfaces;
using SalonBellezaDatos;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SalonBelleza.Logica.Services
{
    public class PagoService : IPagoService
    {
        private readonly AppDbContext _context;

        public PagoService(AppDbContext context)
        {
            _context = context;
        }

        // Si viene fecha, trae los pagos de ese día (corte de caja)
        public async Task<List<PagoDto>> GetAllAsync(DateOnly? fecha)
        {
            var query = QueryConCita();

            if (fecha.HasValue)
            {
                var inicio = fecha.Value.ToDateTime(TimeOnly.MinValue);
                var fin = inicio.AddDays(1);
                query = query.Where(x => x.FechaPago >= inicio && x.FechaPago < fin);
            }

            var pagos = await query.OrderByDescending(x => x.FechaPago).ToListAsync();

            return pagos.Select(ToDto).ToList();
        }

        public async Task<PagoDto> GetByIdAsync(int id)
        {
            var pago = await QueryConCita().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el pago con Id {id}.");

            return ToDto(pago);
        }

        public async Task<PagoDto> RegistrarAsync(CreatePagoDto dto)
        {
            if (!MetodosPago.Todos.Contains(dto.MetodoPago))
                throw new BusinessException($"Método de pago inválido. Valores permitidos: {string.Join(", ", MetodosPago.Todos)}.");

            var cita = await _context.Cita.FirstOrDefaultAsync(x => x.Id == dto.CitaId)
                ?? throw new NotFoundException($"No existe la cita con Id {dto.CitaId}.");

            if (cita.Estado == EstadosCita.Cancelada)
                throw new BusinessException("No se puede pagar una cita cancelada.");

            if (await _context.Pago.AnyAsync(p => p.CitaId == dto.CitaId))
                throw new BusinessException("Esta cita ya fue pagada.");

            var pago = new Pago
            {
                CitaId = cita.Id,
                FechaPago = DateTime.Now,
                MontoPagado = cita.TotalPagar,
                MetodoPago = dto.MetodoPago
            };

            _context.Pago.Add(pago);
            cita.Estado = EstadosCita.Completada;

            // Un solo SaveChanges guarda el pago y el cambio de estado juntos (es atómico)
            await _context.SaveChangesAsync();

            return await GetByIdAsync(pago.Id);
        }

        private IQueryable<Pago> QueryConCita()
        {
            return _context.Pago
                .AsNoTracking()
                .Include(x => x.Cita).ThenInclude(c => c.Cliente)
                .Include(x => x.Cita).ThenInclude(c => c.Empleado);
        }

        private static PagoDto ToDto(Pago x) => new PagoDto
        {
            Id = x.Id,
            CitaId = x.CitaId,
            ClienteNombre = x.Cita.Cliente.Nombre,
            EmpleadoNombre = x.Cita.Empleado.Nombre,
            FechaPago = x.FechaPago,
            MontoPagado = x.MontoPagado,
            MetodoPago = x.MetodoPago
        };
    }

}
