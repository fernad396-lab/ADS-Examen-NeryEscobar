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
    public class EmpleadoService : IEmpleadoService
    {
        private readonly AppDbContext _context;

        public EmpleadoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EmpleadoDto>> GetAllAsync()
        {
            var empleados = await _context.Empleado
                .AsNoTracking()
                .Include(x => x.Especialidad)
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            return empleados.Select(ToDto).ToList();
        }

        public async Task<EmpleadoDto> GetByIdAsync(int id)
        {
            var empleado = await _context.Empleado
                .AsNoTracking()
                .Include(x => x.Especialidad)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el empleado con Id {id}.");

            return ToDto(empleado);
        }

        public async Task<EmpleadoDto> CreateAsync(CreateEmpleadoDto dto)
        {
            await ValidarEspecialidadAsync(dto.EspecialidadId);

            if (await _context.Empleado.AnyAsync(x => x.Codigo == dto.Codigo))
                throw new BusinessException($"Ya existe un empleado con el código {dto.Codigo}.");

            var empleado = new Empleado
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                EspecialidadId = dto.EspecialidadId,
                IsActive = true
            };

            _context.Empleado.Add(empleado);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(empleado.Id);
        }

        public async Task UpdateAsync(int id, UpdateEmpleadoDto dto)
        {
            var empleado = await _context.Empleado.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el empleado con Id {id}.");

            await ValidarEspecialidadAsync(dto.EspecialidadId);

            if (!string.Equals(empleado.Codigo, dto.Codigo, StringComparison.OrdinalIgnoreCase) &&
                await _context.Empleado.AnyAsync(x => x.Codigo == dto.Codigo && x.Id != id))
                throw new BusinessException($"Ya existe otro empleado con el código {dto.Codigo}.");

            empleado.Codigo = dto.Codigo;
            empleado.Nombre = dto.Nombre;
            empleado.Telefono = dto.Telefono;
            empleado.EspecialidadId = dto.EspecialidadId;
            empleado.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var empleado = await _context.Empleado.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el empleado con Id {id}.");

            var hoy = DateOnly.FromDateTime(DateTime.Now);
            var tieneCitasPendientes = await _context.Cita.AnyAsync(c =>
                c.EmpleadoId == id &&
                c.FechaCita >= hoy &&
                (c.Estado == EstadosCita.Solicitud || c.Estado == EstadosCita.Confirmada));

            if (tieneCitasPendientes)
                throw new BusinessException("No se puede desactivar: el empleado tiene citas pendientes.");

            empleado.IsActive = false;
            await _context.SaveChangesAsync();
        }

        private async Task ValidarEspecialidadAsync(int especialidadId)
        {
            if (!await _context.Especialidad.AnyAsync(x => x.Id == especialidadId && x.IsActive))
                throw new NotFoundException($"No existe una especialidad activa con Id {especialidadId}.");
        }

        private static EmpleadoDto ToDto(Empleado x) => new EmpleadoDto
        {
            Id = x.Id,
            Codigo = x.Codigo,
            Nombre = x.Nombre,
            Telefono = x.Telefono,
            EspecialidadId = x.EspecialidadId,
            EspecialidadNombre = x.Especialidad.Nombre,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.Empleado.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el empleado con Id {id}.");

            if (await _context.Cita.AnyAsync(c => c.EmpleadoId == id))
                throw new BusinessException("No se puede eliminar: el empleado tiene citas registradas. Desactívalo para conservar el historial.");

            if (await _context.Horario.AnyAsync(h => h.EmpleadoId == id))
                throw new BusinessException("No se puede eliminar: el empleado tiene horarios registrados. Desactívalo para conservar el historial.");

            _context.Empleado.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }

}
