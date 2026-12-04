using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public sealed class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<PuntoRed> PuntosRed => Set<PuntoRed>();
        public DbSet<RutaTransporte> RutasTransporte => Set<RutaTransporte>();
        public DbSet<TramoRuta> TramosRuta => Set<TramoRuta>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                base.OnConfiguring(optionsBuilder);
            }

            optionsBuilder
                .UseSeeding((context, _) => SeedData(context))
                .UseAsyncSeeding(async (context, _, cancellationToken) =>
                    await SeedDataAsync(context, cancellationToken));
        }

        private static void SeedData(DbContext context)
        {
            SeedDataAsync(context, CancellationToken.None).GetAwaiter().GetResult();
        }

        private static async Task SeedDataAsync(DbContext context, CancellationToken ct)
        {
            var usuariosExistentes = await context.Set<Usuario>()
                .IgnoreQueryFilters()
                .Select(u => u.CodigoUsuario)
                .ToListAsync(ct);

            var nuevosUsuarios = new List<Usuario>();

            if (!usuariosExistentes.Contains("USR-ADMIN-01"))
            {
                nuevosUsuarios.Add(new Usuario
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111101"),
                    CodigoUsuario = "USR-ADMIN-01",
                    NombreCompleto = "Administrador SITP San Cristóbal",
                    Rol = "Admin",
                    Activo = true,
                    IsDeleted = false
                });
            }

            if (!usuariosExistentes.Contains("USR-DISP-01"))
            {
                nuevosUsuarios.Add(new Usuario
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111102"),
                    CodigoUsuario = "USR-DISP-01",
                    NombreCompleto = "Control Operativo Línea",
                    Rol = "Dispatcher",
                    Activo = true,
                    IsDeleted = false
                });
            }

            if (!usuariosExistentes.Contains("USR-COND-01"))
            {
                nuevosUsuarios.Add(new Usuario
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111103"),
                    CodigoUsuario = "USR-COND-01",
                    NombreCompleto = "Conductor Ruta Principal",
                    Rol = "Conductor",
                    CodigoLicencia = "LIC-TAC-001",
                    RutaAsignadaId = Guid.Parse("33333333-3333-3333-3333-333333333301"),
                    Activo = true,
                    IsDeleted = false
                });
            }

            if (!usuariosExistentes.Contains("USR-PASS-01"))
            {
                nuevosUsuarios.Add(new Usuario
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111104"),
                    CodigoUsuario = "USR-PASS-01",
                    NombreCompleto = "Usuario Pasajero Demo",
                    Rol = "Passenger",
                    Activo = true,
                    IsDeleted = false
                });
            }

            if (nuevosUsuarios.Count > 0)
            {
                await context.Set<Usuario>().AddRangeAsync(nuevosUsuarios, ct);
                await context.SaveChangesAsync(ct);
            }

            var puntosExistentes = await context.Set<PuntoRed>()
                .IgnoreQueryFilters()
                .Select(p => p.CodigoPunto)
                .ToListAsync(ct);

            var nuevosPuntos = new List<PuntoRed>();

            if (!puntosExistentes.Contains("SC-PTO-01"))
            {
                nuevosPuntos.Add(new PuntoRed
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222201"),
                    CodigoPunto = "SC-PTO-01",
                    Nombre = "UNET - Entrada Principal",
                    Latitud = 7.79850000m,
                    Longitud = -72.21080000m,
                    TipoPunto = "Paradero",
                    ZonaSector = "Paramillo / UNET",
                    PermiteTransbordo = true,
                    IsDeleted = false
                });
            }

            if (!puntosExistentes.Contains("SC-PTO-02"))
            {
                nuevosPuntos.Add(new PuntoRed
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222202"),
                    CodigoPunto = "SC-PTO-02",
                    Nombre = "Redoma El Punto / 5ta Avenida",
                    Latitud = 7.77750000m,
                    Longitud = -72.22550000m,
                    TipoPunto = "EstacionTransferencia",
                    ZonaSector = "5ta Avenida",
                    PermiteTransbordo = true,
                    CapacidadAndenes = 4,
                    TieneControlManual = true,
                    IsDeleted = false
                });
            }

            if (!puntosExistentes.Contains("SC-PTO-03"))
            {
                nuevosPuntos.Add(new PuntoRed
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222203"),
                    CodigoPunto = "SC-PTO-03",
                    Nombre = "La Concordia - Centro",
                    Latitud = 7.76420000m,
                    Longitud = -72.22680000m,
                    TipoPunto = "Paradero",
                    ZonaSector = "La Concordia",
                    PermiteTransbordo = true,
                    IsDeleted = false
                });
            }

            if (!puntosExistentes.Contains("SC-PTO-04"))
            {
                nuevosPuntos.Add(new PuntoRed
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222204"),
                    CodigoPunto = "SC-PTO-04",
                    Nombre = "Avenida Rotaria / Alterna",
                    Latitud = 7.78200000m,
                    Longitud = -72.21800000m,
                    TipoPunto = "Paradero",
                    ZonaSector = "Rotaria",
                    PermiteTransbordo = false,
                    IsDeleted = false
                });
            }

            if (nuevosPuntos.Count > 0)
            {
                await context.Set<PuntoRed>().AddRangeAsync(nuevosPuntos, ct);
                await context.SaveChangesAsync(ct);
            }

            var rutasExistentes = await context.Set<RutaTransporte>()
                .IgnoreQueryFilters()
                .Select(r => r.CodigoRuta)
                .ToListAsync(ct);

            var rutaAlternaId = Guid.Parse("33333333-3333-3333-3333-333333333302");
            var rutaPrincipalId = Guid.Parse("33333333-3333-3333-3333-333333333301");
            var conductorId = Guid.Parse("11111111-1111-1111-1111-111111111103");

            var nuevasRutas = new List<RutaTransporte>();

            if (!rutasExistentes.Contains("R-ALT-01"))
            {
                nuevasRutas.Add(new RutaTransporte
                {
                    Id = rutaAlternaId,
                    CodigoRuta = "R-ALT-01",
                    NombreComercial = "Variante Rotaria - Concordia",
                    TipoServicio = "Complementaria",
                    TarifaBase = 20.00m,
                    FrecuenciaMinutos = 12,
                    Activa = true,
                    TieneIncidente = false,
                    TipoIncidente = "Ninguno",
                    MinutosRetraso = 0,
                    IsDeleted = false
                });
            }

            if (!rutasExistentes.Contains("R-SC-01"))
            {
                nuevasRutas.Add(new RutaTransporte
                {
                    Id = rutaPrincipalId,
                    CodigoRuta = "R-SC-01",
                    NombreComercial = "Eje UNET - 5ta Avenida - Concordia",
                    TipoServicio = "Troncal",
                    TarifaBase = 20.00m,
                    FrecuenciaMinutos = 10,
                    Activa = true,
                    TieneIncidente = false,
                    TipoIncidente = "Ninguno",
                    MinutosRetraso = 0,
                    RutaAlternativaId = rutaAlternaId,
                    ReportadoPorUsuarioId = conductorId,
                    IsDeleted = false
                });
            }

            if (nuevasRutas.Count > 0)
            {
                await context.Set<RutaTransporte>().AddRangeAsync(nuevasRutas, ct);
                await context.SaveChangesAsync(ct);
            }

            var ptoUnet = Guid.Parse("22222222-2222-2222-2222-222222222201");
            var ptoQuinta = Guid.Parse("22222222-2222-2222-2222-222222222202");
            var ptoConcordia = Guid.Parse("22222222-2222-2222-2222-222222222203");
            var ptoRotaria = Guid.Parse("22222222-2222-2222-2222-222222222204");

            var tramosExistentes = await context.Set<TramoRuta>()
                .IgnoreQueryFilters()
                .Select(t => new { t.RutaId, t.OrdenSecuencia })
                .ToListAsync(ct);

            var nuevosTramos = new List<TramoRuta>();

            if (!tramosExistentes.Any(x => x.RutaId == rutaPrincipalId && x.OrdenSecuencia == 1))
            {
                nuevosTramos.Add(new TramoRuta
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444401"),
                    RutaId = rutaPrincipalId,
                    PuntoOrigenId = ptoUnet,
                    PuntoDestinoId = ptoQuinta,
                    OrdenSecuencia = 1,
                    DistanciaKm = 3.40m,
                    TiempoBaseMinutos = 12,
                    IsDeleted = false
                });
            }

            if (!tramosExistentes.Any(x => x.RutaId == rutaPrincipalId && x.OrdenSecuencia == 2))
            {
                nuevosTramos.Add(new TramoRuta
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444402"),
                    RutaId = rutaPrincipalId,
                    PuntoOrigenId = ptoQuinta,
                    PuntoDestinoId = ptoConcordia,
                    OrdenSecuencia = 2,
                    DistanciaKm = 1.80m,
                    TiempoBaseMinutos = 8,
                    IsDeleted = false
                });
            }

            if (!tramosExistentes.Any(x => x.RutaId == rutaAlternaId && x.OrdenSecuencia == 1))
            {
                nuevosTramos.Add(new TramoRuta
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444403"),
                    RutaId = rutaAlternaId,
                    PuntoOrigenId = ptoUnet,
                    PuntoDestinoId = ptoRotaria,
                    OrdenSecuencia = 1,
                    DistanciaKm = 2.60m,
                    TiempoBaseMinutos = 10,
                    IsDeleted = false
                });
            }

            if (!tramosExistentes.Any(x => x.RutaId == rutaAlternaId && x.OrdenSecuencia == 2))
            {
                nuevosTramos.Add(new TramoRuta
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444404"),
                    RutaId = rutaAlternaId,
                    PuntoOrigenId = ptoRotaria,
                    PuntoDestinoId = ptoConcordia,
                    OrdenSecuencia = 2,
                    DistanciaKm = 2.90m,
                    TiempoBaseMinutos = 11,
                    IsDeleted = false
                });
            }

            if (nuevosTramos.Count > 0)
            {
                await context.Set<TramoRuta>().AddRangeAsync(nuevosTramos, ct);
                await context.SaveChangesAsync(ct);
            }
        }
    }
}