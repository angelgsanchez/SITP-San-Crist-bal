using System;
using System.Collections.Generic;
using System.Text;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.CodigoUsuario)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(u => u.CodigoUsuario)
            .IsUnique();

        builder.Property(u => u.NombreCompleto)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Rol)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(u => u.CodigoLicencia)
            .HasMaxLength(50);

        builder.Property(u => u.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasOne<RutaTransporte>()
            .WithMany()
            .HasForeignKey(u => u.RutaAsignadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(u => !u.IsDeleted);
    }
}
