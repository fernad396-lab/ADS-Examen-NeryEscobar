using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonBellezaDatos.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalonBellezaDatos.Mappings
{
    public class PagoMapping : IEntityTypeConfiguration<Pago>
    {
        public void Configure(EntityTypeBuilder<Pago> builder)
        {

            builder.ToTable("Pago");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CitaId)
                .IsRequired();

            builder.Property(x => x.FechaPago)
                .IsRequired();

            builder.Property(x => x.MontoPagado)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.MetodoPago)
                .IsRequired()
                .HasMaxLength(30);

            
            builder.HasOne(x => x.Cita)
                .WithOne(c => c.Pago)
                .HasForeignKey<Pago>(x => x.CitaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
