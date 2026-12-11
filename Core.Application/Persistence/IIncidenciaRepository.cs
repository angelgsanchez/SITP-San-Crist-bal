using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>
/// Persistencia de las incidencias viales y de las reglas de negocio que
/// dependen de su estado (unicidad de código, control anti-spam, cierre).
/// </summary>
public interface IIncidenciaRepository
{
    /// <summary>Incidencias ordenadas de más reciente a más antigua.</summary>
    Task<IReadOnlyList<IncidenciaVial>> ListRecentAsync(CancellationToken cancellationToken = default);

    /// <summary>Lectura puntual sin seguimiento.</summary>
    Task<IncidenciaVial?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lectura con seguimiento, para verificar / resolver.</summary>
    Task<IncidenciaVial?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Verifica unicidad del código de incidencia antes del reporte.</summary>
    Task<bool> ExistsCodigoAsync(string codigoIncidencia, CancellationToken cancellationToken = default);

    /// <summary>
    /// Control anti-spam: ¿ya existe un reporte en estado <c>Reportada</c>
    /// abierto sobre esta misma línea? Si es así, no se acepta otro.
    /// </summary>
    Task<bool> HasOpenReportOnRouteAsync(Guid rutaId, CancellationToken cancellationToken = default);

    /// <summary>Alta de una incidencia reportada.</summary>
    Task AddAsync(IncidenciaVial incidencia, CancellationToken cancellationToken = default);
}
