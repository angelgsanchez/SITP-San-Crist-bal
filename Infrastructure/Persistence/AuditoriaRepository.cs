using Core.Application.Persistence;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core de <see cref="IAuditoriaRepository"/>.
/// </summary>
public sealed class AuditoriaRepository : IAuditoriaRepository
{
    private const int LimiteRegistros = 500;

    private readonly ApplicationDbContext _context;

    public AuditoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AuditLog>> ListRecentAsync(CancellationToken cancellationToken = default)
        => await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Take(LimiteRegistros)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AuditLog>> ListRecentByEntityAsync(string entityName, CancellationToken cancellationToken = default)
        => await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.EntityName == entityName)
            .OrderByDescending(a => a.CreatedAt)
            .Take(LimiteRegistros)
            .ToListAsync(cancellationToken);
}
