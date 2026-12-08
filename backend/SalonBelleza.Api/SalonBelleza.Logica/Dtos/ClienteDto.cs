using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalonBelleza.Logica.Dtos
{
    public class ClienteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateClienteDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [MaxLength(100), EmailAddress]
        public string? Correo { get; set; }
    }

    public class UpdateClienteDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [MaxLength(100), EmailAddress]
        public string? Correo { get; set; }

        public bool IsActive { get; set; }
    }

}
