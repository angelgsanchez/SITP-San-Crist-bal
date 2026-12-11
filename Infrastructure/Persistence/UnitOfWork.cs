using Core.Application.Persistence;
using Core.Domain.Entities;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core de la unidad de trabajo: encola la bitácora y
/// confirma la transacción sobre el DbContext Scoped de la petición.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public void AddAuditLog(AuditLog log) => _context.AuditLogs.Add(log);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
