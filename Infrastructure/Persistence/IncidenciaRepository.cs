using Core.Application.Persistence;
using Core.Domain.Entities;
using Core.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core de <see cref="IIncidenciaRepository"/>.
/// </summary>
public sealed class IncidenciaRepository : IIncidenciaRepository
{
    private readonly ApplicationDbContext _context;

    public IncidenciaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<IncidenciaVial>> ListRecentAsync(CancellationToken cancellationToken = default)
        => await _context.IncidenciasViales
            .AsNoTracking()
            .OrderByDescending(i => i.CreatedAtUtc)
            .ToListAsync(cancellationToken);

    public Task<IncidenciaVial?> FindAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.IncidenciasViales
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public Task<IncidenciaVial?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.IncidenciasViales
            .FirstOrDefaultAsync(i => i.Id == id, cancellationToken);

    public Task<bool> ExistsCodigoAsync(string codigoIncidencia, CancellationToken cancellationToken = default)
        => _context.IncidenciasViales
            .AsNoTracking()
            .AnyAsync(i => i.CodigoIncidencia == codigoIncidencia, cancellationToken);

    public Task<bool> HasOpenReportOnRouteAsync(Guid rutaId, CancellationToken cancellationToken = default)
        => _context.IncidenciasViales
            .AsNoTracking()
            .AnyAsync(
                i => i.RutaAfectadaId == rutaId && i.Estado == EstadoIncidencia.Reportada,
                cancellationToken);

    public async Task AddAsync(IncidenciaVial incidencia, CancellationToken cancellationToken = default)
        => await _context.IncidenciasViales.AddAsync(incidencia, cancellationToken);
}
