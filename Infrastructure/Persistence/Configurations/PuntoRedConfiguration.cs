using System;
using System.Collections.Generic;
using System.Text;

using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PuntoRedConfiguration : IEntityTypeConfiguration<PuntoRed>
{
    public void Configure(EntityTypeBuilder<PuntoRed> builder)
    {
        builder.ToTable("puntos_red");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.CodigoPunto)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(p => p.CodigoPunto)
            .IsUnique();

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Latitud)
            .IsRequired()
            .HasPrecision(10, 8);

        builder.Property(p => p.Longitud)
            .IsRequired()
            .HasPrecision(11, 8);

        builder.Property(p => p.TipoPunto)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.ZonaSector)
            .HasMaxLength(100);

        builder.Property(p => p.PermiteTransbordo);

        builder.Property(p => p.CapacidadAndenes);

        builder.Property(p => p.TieneControlManual);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}