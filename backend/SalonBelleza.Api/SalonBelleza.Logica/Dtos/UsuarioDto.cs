using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class UsuarioDto
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class CreateUsuarioDto
    {
        [Required, MaxLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, MaxLength(100), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string Rol { get; set; } = string.Empty;
    }

    public class UpdateUsuarioDto
    {
        [Required, MaxLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, MaxLength(100), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string Rol { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        [MinLength(6)]
        public string? NuevaPassword { get; set; }
    }

    public class LoginDto
    {
        [Required, EmailAddress]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }

}
