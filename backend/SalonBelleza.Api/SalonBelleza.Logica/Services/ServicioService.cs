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
    public class ServicioService : IServicioService
    {
        private readonly AppDbContext _context;

        public ServicioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ServicioDto>> GetAllAsync(int? categoriaId)
        {
            var query = _context.Servicio
                .AsNoTracking()
                .Include(x => x.Categoria)
                .AsQueryable();

            if (categoriaId.HasValue)
                query = query.Where(x => x.CategoriaId == categoriaId.Value);

            var servicios = await query.OrderBy(x => x.Nombre).ToListAsync();

            return servicios.Select(ToDto).ToList();
        }

        public async Task<ServicioDto> GetByIdAsync(int id)
        {
            var servicio = await _context.Servicio
                .AsNoTracking()
                .Include(x => x.Categoria)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el servicio con Id {id}.");

            return ToDto(servicio);
        }

        public async Task<ServicioDto> CreateAsync(CreateServicioDto dto)
        {
            await ValidarCategoriaAsync(dto.CategoriaId);

            if (await _context.Servicio.AnyAsync(x => x.Codigo == dto.Codigo))
                throw new BusinessException($"Ya existe un servicio con el código {dto.Codigo}.");

            dto.Nombre = dto.Nombre.Trim();
            if (await _context.Servicio.AnyAsync(x => x.Nombre == dto.Nombre && x.CategoriaId == dto.CategoriaId))
                throw new BusinessException($"Ya existe un servicio llamado {dto.Nombre} en esa categoría.");

            var servicio = new Servicio
            {
                Codigo = dto.Codigo,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                DuracionMinutos = dto.DuracionMinutos,
                CategoriaId = dto.CategoriaId,
                IsActive = true
            };

            _context.Servicio.Add(servicio);
            await _context.SaveChangesAsync();

            return await GetByIdAsync(servicio.Id);
        }

        public async Task UpdateAsync(int id, UpdateServicioDto dto)
        {
            var servicio = await _context.Servicio.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el servicio con Id {id}.");

            await ValidarCategoriaAsync(dto.CategoriaId);

            if (!string.Equals(servicio.Codigo, dto.Codigo, StringComparison.OrdinalIgnoreCase) &&
                await _context.Servicio.AnyAsync(x => x.Codigo == dto.Codigo && x.Id != id))
                throw new BusinessException($"Ya existe otro servicio con el código {dto.Codigo}.");

            dto.Nombre = dto.Nombre.Trim();
            if ((!string.Equals(servicio.Nombre, dto.Nombre, StringComparison.OrdinalIgnoreCase) || servicio.CategoriaId != dto.CategoriaId) &&
                await _context.Servicio.AnyAsync(x => x.Nombre == dto.Nombre && x.CategoriaId == dto.CategoriaId && x.Id != id))
                throw new BusinessException($"Ya existe otro servicio llamado {dto.Nombre} en esa categoría.");

            // Cambiar el precio NO afecta citas viejas: ellas guardan su PrecioAplicado
            servicio.Codigo = dto.Codigo;
            servicio.Nombre = dto.Nombre;
            servicio.Descripcion = dto.Descripcion;
            servicio.Precio = dto.Precio;
            servicio.DuracionMinutos = dto.DuracionMinutos;
            servicio.CategoriaId = dto.CategoriaId;
            servicio.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var servicio = await _context.Servicio.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el servicio con Id {id}.");

            servicio.IsActive = false;
            await _context.SaveChangesAsync();
        }

        private async Task ValidarCategoriaAsync(int categoriaId)
        {
            if (!await _context.CategoriaServicio.AnyAsync(x => x.Id == categoriaId && x.IsActive))
                throw new NotFoundException($"No existe una categoría activa con Id {categoriaId}.");
        }

        private static ServicioDto ToDto(Servicio x) => new ServicioDto
        {
            Id = x.Id,
            Codigo = x.Codigo,
            Nombre = x.Nombre,
            Descripcion = x.Descripcion,
            Precio = x.Precio,
            DuracionMinutos = x.DuracionMinutos,
            CategoriaId = x.CategoriaId,
            CategoriaNombre = x.Categoria.Nombre,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.Servicio.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el servicio con Id {id}.");

            if (await _context.DetalleCita.AnyAsync(d => d.ServicioId == id))
                throw new BusinessException("No se puede eliminar: el servicio ya se usó en citas. Desactívalo para conservar el historial.");

            _context.Servicio.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }
}
