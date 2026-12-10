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
    public class EspecialidadService : IEspecialidadService
    {
        private readonly AppDbContext _context;

        public EspecialidadService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<EspecialidadDto>> GetAllAsync()
        {
            var especialidades = await _context.Especialidad
                .AsNoTracking()
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            return especialidades.Select(ToDto).ToList();
        }

        public async Task<EspecialidadDto> GetByIdAsync(int id)
        {
            var especialidad = await _context.Especialidad.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la especialidad con Id {id}.");

            return ToDto(especialidad);
        }

        public async Task<EspecialidadDto> CreateAsync(CreateEspecialidadDto dto)
        {
            dto.Nombre = dto.Nombre.Trim();
            if (await _context.Especialidad.AnyAsync(x => x.Nombre == dto.Nombre))
                throw new BusinessException($"Ya existe una especialidad con el nombre {dto.Nombre}.");

            var especialidad = new Especialidad
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                IsActive = true
            };

            _context.Especialidad.Add(especialidad);
            await _context.SaveChangesAsync();

            return ToDto(especialidad);
        }

        public async Task UpdateAsync(int id, UpdateEspecialidadDto dto)
        {
            var especialidad = await _context.Especialidad.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la especialidad con Id {id}.");

            dto.Nombre = dto.Nombre.Trim();
            if (!string.Equals(especialidad.Nombre, dto.Nombre, StringComparison.OrdinalIgnoreCase) &&
                await _context.Especialidad.AnyAsync(x => x.Nombre == dto.Nombre && x.Id != id))
                throw new BusinessException($"Ya existe otra especialidad con el nombre {dto.Nombre}.");

            especialidad.Nombre = dto.Nombre;
            especialidad.Descripcion = dto.Descripcion;
            especialidad.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var especialidad = await _context.Especialidad.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la especialidad con Id {id}.");

            if (await _context.Empleado.AnyAsync(e => e.EspecialidadId == id && e.IsActive))
                throw new BusinessException("No se puede desactivar: hay empleados activos con esta especialidad.");

            especialidad.IsActive = false;
            await _context.SaveChangesAsync();
        }

        private static EspecialidadDto ToDto(Especialidad x) => new EspecialidadDto
        {
            Id = x.Id,
            Nombre = x.Nombre,
            Descripcion = x.Descripcion,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.Especialidad.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la especialidad con Id {id}.");

            if (await _context.Empleado.AnyAsync(e => e.EspecialidadId == id))
                throw new BusinessException("No se puede eliminar: la especialidad tiene empleados asignados. Desactívalo para conservar el historial.");

            _context.Especialidad.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }

}
