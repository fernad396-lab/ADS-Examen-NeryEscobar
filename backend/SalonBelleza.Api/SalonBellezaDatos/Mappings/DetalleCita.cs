using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Mappings
{
    public class DetalleCitaMapping : IEntityTypeConfiguration<DetalleCita>
    {
        public void Configure(EntityTypeBuilder<DetalleCita> builder)
        {

            builder.ToTable("DetalleCita");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CitaId)
                .IsRequired();

            builder.Property(x => x.ServicioId)
                .IsRequired();

            builder.Property(x => x.PrecioAplicado)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.DuracionMinutos)
                .IsRequired();

           
            builder.HasOne(x => x.Cita)
                .WithMany(c => c.Detalles)
                .HasForeignKey(x => x.CitaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Servicio)
                .WithMany(s => s.DetallesCita)
                .HasForeignKey(x => x.ServicioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
