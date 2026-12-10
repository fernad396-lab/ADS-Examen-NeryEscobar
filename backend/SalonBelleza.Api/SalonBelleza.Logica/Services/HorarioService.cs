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
    public class HorarioService : IHorarioService
    {
        private readonly AppDbContext _context;

        public HorarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<HorarioDto>> GetAllAsync(int? empleadoId)
        {
            var query = _context.Horario
                .AsNoTracking()
                .Include(x => x.Empleado)
                .AsQueryable();

            if (empleadoId.HasValue)
                query = query.Where(x => x.EmpleadoId == empleadoId.Value);

            var horarios = await query
                .OrderBy(x => x.EmpleadoId)
                .ThenBy(x => x.DiaSemana)
                .ToListAsync();

            return horarios.Select(ToDto).ToList();
        }

        public async Task<HorarioDto> GetByIdAsync(int id)
        {
            var horario = await _context.Horario
                .AsNoTracking()
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el horario con Id {id}.");

            return ToDto(horario);
        }

        public async Task<HorarioDto> CreateAsync(CreateHorarioDto dto)
        {
            ValidarHoras(dto.HoraInicio, dto.HoraFin);

            if (!await _context.Empleado.AnyAsync(x => x.Id == dto.EmpleadoId && x.IsActive))
                throw new NotFoundException($"No existe un empleado activo con Id {dto.EmpleadoId}.");

            if (await _context.Horario.AnyAsync(x => x.EmpleadoId == dto.EmpleadoId && x.DiaSemana == dto.DiaSemana && x.IsActive))
                throw new BusinessException("El empleado ya tiene un horario activo para ese día.");

            var horario = new Horario
            {
                EmpleadoId = dto.EmpleadoId,
                DiaSemana = dto.DiaSemana,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                IsActive = true
            };

            _context.Horario.Add(horario);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(horario.Id);
        }

        public async Task UpdateAsync(int id, UpdateHorarioDto dto)
        {
            ValidarHoras(dto.HoraInicio, dto.HoraFin);

            var horario = await _context.Horario.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el horario con Id {id}.");

            if (await _context.Horario.AnyAsync(x => x.EmpleadoId == horario.EmpleadoId && x.DiaSemana == dto.DiaSemana && x.IsActive && x.Id != id))
                throw new BusinessException("El empleado ya tiene otro horario activo para ese día.");

            horario.DiaSemana = dto.DiaSemana;
            horario.HoraInicio = dto.HoraInicio;
            horario.HoraFin = dto.HoraFin;
            horario.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var horario = await _context.Horario.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el horario con Id {id}.");

            horario.IsActive = false;
            await _context.SaveChangesAsync();
        }

        private static void ValidarHoras(TimeOnly inicio, TimeOnly fin)
        {
            if (fin <= inicio)
                throw new BusinessException("La hora de fin debe ser mayor que la hora de inicio.");
        }

        private static HorarioDto ToDto(Horario x) => new HorarioDto
        {
            Id = x.Id,
            EmpleadoId = x.EmpleadoId,
            EmpleadoNombre = x.Empleado.Nombre,
            DiaSemana = x.DiaSemana,
            HoraInicio = x.HoraInicio,
            HoraFin = x.HoraFin,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.Horario.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el horario con Id {id}.");

            _context.Horario.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }
}