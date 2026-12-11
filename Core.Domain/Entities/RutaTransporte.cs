using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Línea formal de transporte dentro de la red de San Cristóbal.
/// </summary>
public sealed class RutaTransporte : BaseEntity
{
    public string CodigoRuta { get; set; } = string.Empty;
    public string NombreComercial { get; set; } = string.Empty;

    /// <summary>Troncal, Alimentadora, Complementaria o Suburbana.</summary>
    public TipoServicio TipoServicio { get; set; } = TipoServicio.Troncal;

    public decimal TarifaBase { get; set; }
    public int FrecuenciaMinutos { get; set; }

    /// <summary>
    /// Estado operativo de la línea. <c>false</c> = <b>suspensión operativa temporal</b>
    /// (obras, huelga, paro de servicio): la línea permanece en el catálogo, no se
    /// elimina ninguna fila y puede reactivarse con <c>PUT /api/v1/rutas/{id}</c>.
    /// <para>
    /// No confundir con <see cref="BaseEntity.IsDeleted"/>, que es el
    /// <b>borrado lógico definitivo</b>: lo marca el DELETE y lo excluye de todas las
    /// consultas el filtro global <c>HasQueryFilter(x =&gt; !x.IsDeleted)</c>.
    /// </para>
    /// </summary>
    public bool Activa { get; set; } = true;

    // Estado operativo denormalizado: se refleja al crear/resolver una IncidenciaVial.
    public bool TieneIncidente { get; set; }
    public TipoAlerta? TipoAlertaActiva { get; set; }
    public int MinutosRetraso { get; set; }

    /// <summary>Ruta a la que se desvían las unidades mientras dure la incidencia.</summary>
    public Guid? RutaAlternativaId { get; set; }
}
