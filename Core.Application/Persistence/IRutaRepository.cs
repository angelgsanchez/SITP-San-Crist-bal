using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>
/// Consultas y altas del catálogo maestro de líneas.
/// Todas las lecturas se sirven sin seguimiento; <see cref="FindForUpdateAsync"/>
/// devuelve la entidad rastreada, reservada a quien va a modificarla.
/// </summary>
public interface IRutaRepository
{
    /// <summary>Líneas ordenadas por código de ruta (listado del catálogo).</summary>
    Task<IReadOnlyList<RutaTransporte>> ListOrderedByCodigoAsync(CancellationToken cancellationToken = default);

    /// <summary>Lectura puntual sin seguimiento.</summary>
    Task<RutaTransporte?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Lectura con seguimiento, para las operaciones que mutan la entidad.</summary>
    Task<RutaTransporte?> FindForUpdateAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Verifica unicidad del código de ruta antes del alta.</summary>
    Task<bool> ExistsCodigoAsync(string codigoRuta, CancellationToken cancellationToken = default);

    /// <summary>Indica si la línea tiene incidencias sin resolver (bloquea el borrado).</summary>
    Task<bool> HasOpenIncidentsAsync(Guid rutaId, CancellationToken cancellationToken = default);

    /// <summary>Alta de una línea nueva.</summary>
    Task AddAsync(RutaTransporte ruta, CancellationToken cancellationToken = default);
}
