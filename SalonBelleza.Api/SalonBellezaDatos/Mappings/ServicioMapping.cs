using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Mappings
{
    public class ServicioMapping : IEntityTypeConfiguration<Servicio>
    {
        public void Configure(EntityTypeBuilder<Servicio> builder)
        {

            builder.ToTable("Servicio");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Codigo)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(75);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(500);

            builder.Property(x => x.Precio)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.DuracionMinutos)
                .IsRequired();

            builder.Property(x => x.CategoriaId)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasIndex(x => x.Codigo)
                .IsUnique();

            builder.HasOne(x => x.Categoria)
                .WithMany(c => c.Servicios)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
