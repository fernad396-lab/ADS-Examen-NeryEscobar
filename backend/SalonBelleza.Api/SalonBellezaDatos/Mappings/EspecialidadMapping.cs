using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Mappings
{
    public class EspecialidadMapping : IEntityTypeConfiguration<Especialidad>
    {
        public void Configure(EntityTypeBuilder<Especialidad> builder)
        {

            builder.ToTable("Especialidad");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Nombre)
                .IsRequired()
                .HasMaxLength(60);

            builder.Property(x => x.Descripcion)
                .HasMaxLength(200);

            builder.Property(x => x.IsActive)
                .IsRequired();
        }
    }
}
