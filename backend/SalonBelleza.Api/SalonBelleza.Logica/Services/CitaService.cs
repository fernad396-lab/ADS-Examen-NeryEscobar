using SalonBelleza.Logica.Constants;
using SalonBelleza.Logica.Domain;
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
    public class CitaService : ICitaService
    {
        private readonly AppDbContext _context;

        public CitaService(AppDbContext context)
        {
            _context = context;
        }

        // Filtros opcionales para la agenda: por fecha, estado y/o empleado
        public async Task<List<CitaDto>> GetAllAsync(DateOnly? fecha, string? estado, int? empleadoId)
        {
            var query = QueryConDetalles();

            if (fecha.HasValue)
                query = query.Where(x => x.FechaCita == fecha.Value);

            if (!string.IsNullOrWhiteSpace(estado))
                query = query.Where(x => x.Estado == estado);

            if (empleadoId.HasValue)
                query = query.Where(x => x.EmpleadoId == empleadoId.Value);

            var citas = await query
                .OrderBy(x => x.FechaCita)
                .ThenBy(x => x.HoraInicio)
                .ToListAsync();

            return citas.Select(ToDto).ToList();
        }

        public async Task<CitaDto> GetByIdAsync(int id)
        {
            var cita = await QueryConDetalles().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la cita con Id {id}.");

            return ToDto(cita);
        }

        // MAESTRO-DETALLE: crea la cita (maestro) y sus servicios (detalle) en una transacción
        public async Task<CitaDto> CreateAsync(CreateCitaDto dto)
        {
            if (!await _context.Cliente.AnyAsync(x => x.Id == dto.ClienteId && x.IsActive))
                throw new NotFoundException($"No existe un cliente activo con Id {dto.ClienteId}.");

            var calculo = await ValidarYCalcularAsync(dto.EmpleadoId, dto.FechaCita, dto.HoraInicio, dto.ServicioIds, null);

            var cita = new Cita
            {
                ClienteId = dto.ClienteId,
                EmpleadoId = dto.EmpleadoId,
                FechaCita = dto.FechaCita,
                HoraInicio = dto.HoraInicio,
                HoraFin = calculo.HoraFin,
                TotalPagar = calculo.Total,
                Estado = EstadosCita.Solicitud,
                Detalles = CrearDetalles(calculo.Servicios)
            };

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // EF guarda la cita y sus detalles juntos (los detalles van en la colección)
                _context.Cita.Add(cita);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return await GetByIdAsync(cita.Id);
        }

        // Reprogramar: reemplaza los detalles y recalcula total y hora fin
        public async Task<CitaDto> UpdateAsync(int id, UpdateCitaDto dto)
        {
            var cita = await _context.Cita
                .Include(x => x.Detalles)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la cita con Id {id}.");

            if (cita.Estado == EstadosCita.Completada || cita.Estado == EstadosCita.Cancelada)
                throw new BusinessException($"No se puede modificar una cita en estado {cita.Estado}.");

            var calculo = await ValidarYCalcularAsync(dto.EmpleadoId, dto.FechaCita, dto.HoraInicio, dto.ServicioIds, id);

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Borrar los detalles viejos
                _context.DetalleCita.RemoveRange(cita.Detalles);

                // 2. Actualizar el maestro
                cita.EmpleadoId = dto.EmpleadoId;
                cita.FechaCita = dto.FechaCita;
                cita.HoraInicio = dto.HoraInicio;
                cita.HoraFin = calculo.HoraFin;
                cita.TotalPagar = calculo.Total;

                // 3. Agregar los detalles nuevos
                foreach (var detalle in CrearDetalles(calculo.Servicios))
                {
                    detalle.CitaId = cita.Id;
                    _context.DetalleCita.Add(detalle);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return await GetByIdAsync(id);
        }

        public async Task ConfirmarAsync(int id)
        {
            var cita = await _context.Cita.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la cita con Id {id}.");

            if (cita.Estado != EstadosCita.Solicitud)
                throw new BusinessException($"Solo se pueden confirmar citas en estado Solicitud. Estado actual: {cita.Estado}.");

            cita.Estado = EstadosCita.Confirmada;
            await _context.SaveChangesAsync();
        }

        public async Task CancelarAsync(int id)
        {
            var cita = await _context.Cita.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la cita con Id {id}.");

            if (cita.Estado == EstadosCita.Completada)
                throw new BusinessException("No se puede cancelar una cita que ya fue completada y pagada.");

            if (cita.Estado == EstadosCita.Cancelada)
                throw new BusinessException("La cita ya está cancelada.");

            cita.Estado = EstadosCita.Cancelada;
            await _context.SaveChangesAsync();
        }

        private async Task<(List<Servicio> Servicios, TimeOnly HoraFin, decimal Total)> ValidarYCalcularAsync(
            int empleadoId, DateOnly fecha, TimeOnly horaInicio, List<int> servicioIds, int? citaIdExcluir)
        {
            if (servicioIds == null || servicioIds.Count == 0)
                throw new BusinessException("Debe seleccionar al menos un servicio.");

            var ahora = DateTime.Now;
            var hoy = DateOnly.FromDateTime(ahora);
            if (fecha < hoy)
                throw new BusinessException("No se pueden agendar citas en fechas pasadas.");

            // Para el día de hoy, la hora de inicio debe ser posterior a la hora actual
            if (fecha == hoy && horaInicio <= TimeOnly.FromDateTime(ahora))
                throw new BusinessException($"La hora {horaInicio:HH:mm} ya pasó. Para hoy elige una hora posterior a las {ahora:HH:mm}.");

            if (!await _context.Empleado.AnyAsync(x => x.Id == empleadoId && x.IsActive))
                throw new NotFoundException($"No existe un empleado activo con Id {empleadoId}.");

            // 1. Validar que existan todos los servicios
            var idsUnicos = servicioIds.Distinct().ToList();

            var servicios = await _context.Servicio
                .Where(s => idsUnicos.Contains(s.Id) && s.IsActive)
                .ToListAsync();

            if (servicios.Count != idsUnicos.Count)
            {
                var faltantes = idsUnicos.Except(servicios.Select(s => s.Id));
                throw new NotFoundException($"No existen o están inactivos los servicios con Id: {string.Join(", ", faltantes)}.");
            }

            // 2. Calcular total y hora fin sumando precios y duraciones
            var total = servicios.Sum(s => s.Precio);
            var duracionTotal = servicios.Sum(s => s.DuracionMinutos);
            var horaFin = horaInicio.AddMinutes(duracionTotal);

            if (horaFin <= horaInicio)
                throw new BusinessException("La cita no puede pasar de la medianoche.");

            // 3. Validar que el empleado trabaje ese día y en ese rango de horas
            var diaSemana = ReglasCita.ObtenerDiaSemana(fecha);

            var dentroDeHorario = await _context.Horario.AnyAsync(h =>
                h.EmpleadoId == empleadoId &&
                h.IsActive &&
                h.DiaSemana == diaSemana &&
                h.HoraInicio <= horaInicio &&
                h.HoraFin >= horaFin);

            if (!dentroDeHorario)
                throw new BusinessException("El empleado no trabaja ese día o la cita queda fuera de su horario.");

            // 4. Validar traslape: dos rangos se cruzan si InicioA < FinB y InicioB < FinA
            var hayTraslape = await _context.Cita.AnyAsync(c =>
                c.EmpleadoId == empleadoId &&
                c.FechaCita == fecha &&
                c.Estado != EstadosCita.Cancelada &&
                (citaIdExcluir == null || c.Id != citaIdExcluir) &&
                c.HoraInicio < horaFin &&
                horaInicio < c.HoraFin);

            if (hayTraslape)
                throw new BusinessException($"El empleado ya tiene otra cita entre {horaInicio:HH:mm} y {horaFin:HH:mm} ese día.");

            return (servicios, horaFin, total);
        }

        // Copia precio y duración actuales del servicio al detalle (historial de precio)
        private static List<DetalleCita> CrearDetalles(List<Servicio> servicios)
        {
            return servicios.Select(s => new DetalleCita
            {
                ServicioId = s.Id,
                PrecioAplicado = s.Precio,
                DuracionMinutos = s.DuracionMinutos
            }).ToList();
        }

        private IQueryable<Cita> QueryConDetalles()
        {
            return _context.Cita
                .AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Empleado)
                .Include(x => x.Pago)
                .Include(x => x.Detalles)
                    .ThenInclude(d => d.Servicio);
        }

        private static CitaDto ToDto(Cita x) => new CitaDto
        {
            Id = x.Id,
            ClienteId = x.ClienteId,
            ClienteNombre = x.Cliente.Nombre,
            EmpleadoId = x.EmpleadoId,
            EmpleadoNombre = x.Empleado.Nombre,
            FechaCita = x.FechaCita,
            HoraInicio = x.HoraInicio,
            HoraFin = x.HoraFin,
            TotalPagar = x.TotalPagar,
            Estado = x.Estado,
            Pagada = x.Pago != null,
            Detalles = x.Detalles.Select(d => new DetalleCitaDto
            {
                ServicioId = d.ServicioId,
                ServicioNombre = d.Servicio.Nombre,
                PrecioAplicado = d.PrecioAplicado,
                DuracionMinutos = d.DuracionMinutos
            }).ToList()
        };
    }
}
