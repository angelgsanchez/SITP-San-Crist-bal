using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>
/// Frontera de escritura compartida por los servicios: encola los registros de
/// bitácora y confirma la transacción en una sola llamada.
///
/// La implementa Infrastructure (EF Core 10). De este modo Core.Application
/// no referencia Microsoft.EntityFrameworkCore (Arquitectura Onion / DIP).
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Encola un registro de auditoría; se persiste en la misma transacción
    /// que el cambio que lo origina.
    /// </summary>
    void AddAuditLog(AuditLog log);

    /// <summary>Confirma todos los cambios encolados en la unidad de trabajo.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
