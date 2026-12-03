using System;
using System.Collections.Generic;
using System.Text;

using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class TramoRutaConfiguration : IEntityTypeConfiguration<TramoRuta>
{
    public void Configure(EntityTypeBuilder<TramoRuta> builder)
    {
        builder.ToTable("tramos_ruta");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.OrdenSecuencia)
            .IsRequired();

        builder.Property(t => t.DistanciaKm)
            .IsRequired()
            .HasPrecision(6, 2);

        builder.Property(t => t.TiempoBaseMinutos)
            .IsRequired();

        builder.HasIndex(t => new { t.RutaId, t.OrdenSecuencia })
            .IsUnique();

        builder.HasOne<RutaTransporte>()
            .WithMany()
            .HasForeignKey(t => t.RutaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PuntoRed>()
            .WithMany()
            .HasForeignKey(t => t.PuntoOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<PuntoRed>()
            .WithMany()
            .HasForeignKey(t => t.PuntoDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(t => !t.IsDeleted);
    }
}
