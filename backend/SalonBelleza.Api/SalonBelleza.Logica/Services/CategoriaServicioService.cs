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
    public class CategoriaServicioService : ICategoriaServicioService
    {
        private readonly AppDbContext _context;

        public CategoriaServicioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CategoriaServicioDto>> GetAllAsync()
        {
            var categorias = await _context.CategoriaServicio
                .AsNoTracking()
                .OrderBy(x => x.Nombre)
                .ToListAsync();

            return categorias.Select(ToDto).ToList();
        }

        public async Task<CategoriaServicioDto> GetByIdAsync(int id)
        {
            var categoria = await _context.CategoriaServicio.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la categoría con Id {id}.");

            return ToDto(categoria);
        }

        public async Task<CategoriaServicioDto> CreateAsync(CreateCategoriaServicioDto dto)
        {
            dto.Nombre = dto.Nombre.Trim();
            if (await _context.CategoriaServicio.AnyAsync(x => x.Nombre == dto.Nombre))
                throw new BusinessException($"Ya existe una categoría con el nombre {dto.Nombre}.");

            var categoria = new CategoriaServicio
            {
                Nombre = dto.Nombre,
                IsActive = true
            };

            _context.CategoriaServicio.Add(categoria);
            await _context.SaveChangesAsync();

            return ToDto(categoria);
        }

        public async Task UpdateAsync(int id, UpdateCategoriaServicioDto dto)
        {
            var categoria = await _context.CategoriaServicio.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la categoría con Id {id}.");

            dto.Nombre = dto.Nombre.Trim();
            if (!string.Equals(categoria.Nombre, dto.Nombre, StringComparison.OrdinalIgnoreCase) &&
                await _context.CategoriaServicio.AnyAsync(x => x.Nombre == dto.Nombre && x.Id != id))
                throw new BusinessException($"Ya existe otra categoría con el nombre {dto.Nombre}.");

            categoria.Nombre = dto.Nombre;
            categoria.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var categoria = await _context.CategoriaServicio.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la categoría con Id {id}.");

            if (await _context.Servicio.AnyAsync(s => s.CategoriaId == id && s.IsActive))
                throw new BusinessException("No se puede desactivar: la categoría tiene servicios activos.");

            categoria.IsActive = false;
            await _context.SaveChangesAsync();
        }

        private static CategoriaServicioDto ToDto(CategoriaServicio x) => new CategoriaServicioDto
        {
            Id = x.Id,
            Nombre = x.Nombre,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.CategoriaServicio.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe la categoría con Id {id}.");

            if (await _context.Servicio.AnyAsync(s => s.CategoriaId == id))
                throw new BusinessException("No se puede eliminar: la categoría tiene servicios registrados. Desactívalo para conservar el historial.");

            _context.CategoriaServicio.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }

}
