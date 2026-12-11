using Core.Application.Persistence;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core de <see cref="ICatalogoRepository"/>.
/// </summary>
public sealed class CatalogoRepository : ICatalogoRepository
{
    private readonly ApplicationDbContext _context;

    public CatalogoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PuntoRed>> ListPuntosOrderedByCodigoAsync(CancellationToken cancellationToken = default)
        => await _context.PuntosRed
            .AsNoTracking()
            .OrderBy(p => p.CodigoPunto)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<FranjaHoraria>> ListFranjasOrderedByHoraAsync(CancellationToken cancellationToken = default)
        => await _context.FranjasHorarias
            .AsNoTracking()
            .OrderBy(f => f.HoraInicio)
            .ToListAsync(cancellationToken);
}
