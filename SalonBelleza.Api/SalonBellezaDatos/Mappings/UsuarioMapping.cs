using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Mappings
{
    public class UsuarioMapping : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {

            builder.ToTable("Usuario");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.NombreCompleto)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Correo)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PasswordHash)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(x => x.Rol)
                .IsRequired()
                .HasMaxLength(30);

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasIndex(x => x.Correo)
                .IsUnique();
        }
    }
}
