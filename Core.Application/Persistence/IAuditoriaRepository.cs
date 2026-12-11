using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>
/// Lecturas de la bitácora transaccional (tabla <c>audit_logs</c>).
/// Es una tabla <c>append-only</c>: solo se inserta vía <see cref="IUnitOfWork"/>,
/// nunca se actualiza ni se borra.
/// </summary>
public interface IAuditoriaRepository
{
    /// <summary>Últimos 500 registros de la bitácora, del más reciente al más antiguo.</summary>
    Task<IReadOnlyList<AuditLog>> ListRecentAsync(CancellationToken cancellationToken = default);

    /// <summary>Últimos 500 registros de una entidad concreta (p. ej. <c>RutaTransporte</c>).</summary>
    Task<IReadOnlyList<AuditLog>> ListRecentByEntityAsync(string entityName, CancellationToken cancellationToken = default);
}
