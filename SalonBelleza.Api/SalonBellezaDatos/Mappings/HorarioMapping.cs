using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Mappings
{
    public class HorarioMapping : IEntityTypeConfiguration<Horario>
    {
        public void Configure(EntityTypeBuilder<Horario> builder)
        {

            builder.ToTable("Horario");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmpleadoId)
                .IsRequired();

            builder.Property(x => x.DiaSemana)
                .IsRequired();

            builder.Property(x => x.HoraInicio)
                .IsRequired();

            builder.Property(x => x.HoraFin)
                .IsRequired();

            builder.Property(x => x.IsActive)
                .IsRequired();

            builder.HasOne(x => x.Empleado)
                .WithMany(e => e.Horarios)
                .HasForeignKey(x => x.EmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
