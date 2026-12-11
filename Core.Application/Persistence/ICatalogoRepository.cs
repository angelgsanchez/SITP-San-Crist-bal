using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>Lecturas de los catálogos de referencia: puntos de la red y franjas horarias.</summary>
public interface ICatalogoRepository
{
    /// <summary>Paraderos y estaciones ordenados por código.</summary>
    Task<IReadOnlyList<PuntoRed>> ListPuntosOrderedByCodigoAsync(CancellationToken cancellationToken = default);

    /// <summary>Franjas horarias ordenadas por hora de inicio.</summary>
    Task<IReadOnlyList<FranjaHoraria>> ListFranjasOrderedByHoraAsync(CancellationToken cancellationToken = default);
}
