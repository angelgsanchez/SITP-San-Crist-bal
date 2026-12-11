using Core.Application.Persistence;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core de <see cref="IRutaRepository"/>.
/// Las lecturas usan .AsNoTracking() (Fase 2) y el borrado es lógico,
/// respetando el HasQueryFilter de RutaTransporteConfiguration.
/// </summary>
public sealed class RutaRepository : IRutaRepository
{
    private readonly ApplicationDbContext _context;

    public RutaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RutaTransporte>> ListOrderedByCodigoAsync(CancellationToken cancellationToken = default)
        => await _context.RutasTransporte
            .AsNoTracking()
            .OrderBy(r => r.CodigoRuta)
            .ToListAsync(cancellationToken);

    public Task<RutaTransporte?> FindAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.RutasTransporte
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<RutaTransporte?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.RutasTransporte
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public Task<bool> ExistsCodigoAsync(string codigoRuta, CancellationToken cancellationToken = default)
        => _context.RutasTransporte
            .AsNoTracking()
            .AnyAsync(r => r.CodigoRuta == codigoRuta, cancellationToken);

    public Task<bool> HasOpenIncidentsAsync(Guid rutaId, CancellationToken cancellationToken = default)
        => _context.IncidenciasViales
            .AsNoTracking()
            .AnyAsync(
                i => i.RutaAfectadaId == rutaId && i.Estado != EstadoIncidencia.Resuelta,
                cancellationToken);

    public async Task AddAsync(RutaTransporte ruta, CancellationToken cancellationToken = default)
        => await _context.RutasTransporte.AddAsync(ruta, cancellationToken);
}
