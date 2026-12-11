using Core.Application.Dtos;
using Core.Application.Persistence;

namespace Core.Application.Services;

/// <summary>
/// Lectura de la bitácora transaccional (AuditLog). De solo lectura y sin seguimiento.
/// El acceso a la tabla queda en <see cref="IAuditoriaRepository"/> (Infrastructure).
/// </summary>
public sealed class AuditoriaService : IAuditoriaService
{
    private readonly IAuditoriaRepository _auditoria;

    public AuditoriaService(IAuditoriaRepository auditoria)
    {
        _auditoria = auditoria;
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var registros = await _auditoria.ListRecentAsync(cancellationToken);

        return registros.Select(Map).ToList();
    }

    public async Task<IReadOnlyList<AuditLogDto>> GetByEntityAsync(
        string entityName,
        CancellationToken cancellationToken = default)
    {
        var registros = await _auditoria.ListRecentByEntityAsync(entityName, cancellationToken);

        return registros.Select(Map).ToList();
    }

    private static AuditLogDto Map(Core.Domain.Entities.AuditLog a) => new(
        a.Id,
        a.EntityName,
        a.EntityId,
        a.Action,
        a.ChangesJson,
        a.IpAddress,
        a.CreatedAt);
}
