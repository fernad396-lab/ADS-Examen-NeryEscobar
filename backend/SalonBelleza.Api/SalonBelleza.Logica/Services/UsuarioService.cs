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
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UsuarioDto>> GetAllAsync()
        {
            var usuarios = await _context.Usuario
                .AsNoTracking()
                .OrderBy(x => x.NombreCompleto)
                .ToListAsync();

            return usuarios.Select(ToDto).ToList();
        }

        public async Task<UsuarioDto> GetByIdAsync(int id)
        {
            var usuario = await _context.Usuario.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el usuario con Id {id}.");

            return ToDto(usuario);
        }

        public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto dto)
        {
            ValidarRol(dto.Rol);

            if (await _context.Usuario.AnyAsync(x => x.Correo == dto.Correo))
                throw new BusinessException($"Ya existe un usuario con el correo {dto.Correo}.");

            var usuario = new Usuario
            {
                NombreCompleto = dto.NombreCompleto,
                Correo = dto.Correo,
                PasswordHash = PasswordHasher.Hash(dto.Password),
                Rol = dto.Rol,
                IsActive = true
            };

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            return ToDto(usuario);
        }

        public async Task UpdateAsync(int id, UpdateUsuarioDto dto)
        {
            ValidarRol(dto.Rol);

            var usuario = await _context.Usuario.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el usuario con Id {id}.");

            if (!string.Equals(usuario.Correo, dto.Correo, StringComparison.OrdinalIgnoreCase) &&
                await _context.Usuario.AnyAsync(x => x.Correo == dto.Correo && x.Id != id))
                throw new BusinessException($"Ya existe otro usuario con el correo {dto.Correo}.");

            usuario.NombreCompleto = dto.NombreCompleto;
            usuario.Correo = dto.Correo;
            usuario.Rol = dto.Rol;
            usuario.IsActive = dto.IsActive;

            if (!string.IsNullOrWhiteSpace(dto.NuevaPassword))
                usuario.PasswordHash = PasswordHasher.Hash(dto.NuevaPassword);

            await _context.SaveChangesAsync();
        }

        // Borrado lógico: solo se desactiva
        public async Task DeleteAsync(int id)
        {
            var usuario = await _context.Usuario.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el usuario con Id {id}.");

            usuario.IsActive = false;
            await _context.SaveChangesAsync();
        }

        public async Task<UsuarioDto> LoginAsync(LoginDto dto)
        {
            var usuario = await _context.Usuario.AsNoTracking().FirstOrDefaultAsync(x => x.Correo == dto.Correo);

            if (usuario == null || !PasswordHasher.Verificar(dto.Password, usuario.PasswordHash))
                throw new BusinessException("Correo o contraseña incorrectos.");

            if (!usuario.IsActive)
                throw new BusinessException("El usuario está inactivo.");

            return ToDto(usuario);
        }

        private static void ValidarRol(string rol)
        {
            if (!Roles.Todos.Contains(rol))
                throw new BusinessException($"Rol inválido. Valores permitidos: {string.Join(", ", Roles.Todos)}.");
        }

        private static UsuarioDto ToDto(Usuario x) => new UsuarioDto
        {
            Id = x.Id,
            NombreCompleto = x.NombreCompleto,
            Correo = x.Correo,
            Rol = x.Rol,
            IsActive = x.IsActive
        };

        // Eliminación definitiva: solo se permite si no tiene registros relacionados.
        // Si los tiene, se debe desactivar (DeleteAsync) para conservar el historial.
        public async Task EliminarAsync(int id)
        {
            var entidad = await _context.Usuario.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new NotFoundException($"No existe el usuario con Id {id}.");

            _context.Usuario.Remove(entidad);
            await _context.SaveChangesAsync();
        }
    }

}
