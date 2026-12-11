namespace Core.Domain.Entities;

/// <summary>
/// Base de todas las entidades del dominio (Propuesta Sección 3).
/// CreatedAtUtc / UpdatedAtUtc sostienen la trazabilidad de auditoría;
/// IsDeleted sostiene el borrado lógico filtrado con HasQueryFilter.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Marca temporal de creación en UTC (siempre no nulo).</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Marca temporal de última modificación en UTC; null si nunca se modificó.</summary>
    public DateTime? UpdatedAtUtc { get; set; }

    /// <summary>
    /// Borrado lógico. Nunca se elimina la fila físicamente. Lo marca el DELETE y lo
    /// excluye de todas las consultas el filtro global
    /// <c>HasQueryFilter(x =&gt; !x.IsDeleted)</c>: es la forma <b>definitiva</b> de
    /// retirar un registro. No confundir con la suspensión operativa temporal
    /// (<c>RutaTransporte.Activa = false</c>), que es reversible y sí sigue visible.
    /// </summary>
    public bool IsDeleted { get; set; }
}
