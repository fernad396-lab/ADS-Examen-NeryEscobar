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
    public class ClienteService : IClienteService
    {
        private readonly AppDbContext _context;

        public ClienteService(AppDbContext context)
        {
            _context = context;
        }

        // Filtros opcionales: si vienen, se aplican; si no, trae todos
        public async Task<List<ClienteDto>> GetAllAsync(string? nombre, string? telefono)
        {
            var query = _context.Cliente.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
                query = query.Where(x => x.Nombre.Contains(nombre));

            if (!string.IsNullOrWhiteSpace(telefono))
                query = query.Where(x => x.Telefono.Contains(telefono));

            var clientes = await query.OrderBy(x => x.Nombre).ToListAsync();

            return clientes.Select(ToDto).ToList();
        }

        public async Task<ClienteDto> GetByIdAsync(int id)
        {
            var cliente = await _context.Cliente.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el cliente con Id {id}.");

            return ToDto(cliente);
        }

        public async Task<ClienteDto> CreateAsync(CreateClienteDto dto)
        {
            if (await _context.Cliente.AnyAsync(x => x.Telefono == dto.Telefono))
                throw new BusinessException($"Ya existe un cliente con el teléfono {dto.Telefono}.");

            if (!string.IsNullOrWhiteSpace(dto.Correo) && await _context.Cliente.AnyAsync(x => x.Correo == dto.Correo))
                throw new BusinessException($"Ya existe un cliente con el correo {dto.Correo}.");

            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                FechaRegistro = DateTime.Now,
                IsActive = true
            };

            _context.Cliente.Add(cliente);
            await _context.SaveChangesAsync();

            return ToDto(cliente);
        }

        public async Task UpdateAsync(int id, UpdateClienteDto dto)
        {
            var cliente = await _context.Cliente.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el cliente con Id {id}.");

            if (cliente.Telefono != dto.Telefono &&
                await _context.Cliente.AnyAsync(x => x.Telefono == dto.Telefono && x.Id != id))
                throw new BusinessException($"Ya existe otro cliente con el teléfono {dto.Telefono}.");

            if (!string.IsNullOrWhiteSpace(dto.Correo) && !string.Equals(cliente.Correo, dto.Correo, StringComparison.OrdinalIgnoreCase) &&
                await _context.Cliente.AnyAsync(x => x.Correo == dto.Correo && x.Id != id))
                throw new BusinessException($"Ya existe otro cliente con el correo {dto.Correo}.");

            cliente.Nombre = dto.Nombre;
            cliente.Telefono = dto.Telefono;
            cliente.Correo = dto.Correo;
            cliente.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var cliente = await _context.Cliente.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el cliente con Id {id}.");

            cliente.IsActive = false;
            await _context.SaveChangesAsync();
        }

        private static ClienteDto ToDto(Cliente x) => new ClienteDto
        {
            Id = x.Id,
            Nombre = x.Nombre,
            Telefono = x.Telefono,
            Correo = x.Correo,
            FechaRegistro = x.FechaRegistro,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.Cliente.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el cliente con Id {id}.");

            if (await _context.Cita.AnyAsync(c => c.ClienteId == id))
                throw new BusinessException("No se puede eliminar: el cliente tiene citas registradas. Desactívalo para conservar el historial.");

            _context.Cliente.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }

}
