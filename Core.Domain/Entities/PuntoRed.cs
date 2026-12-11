using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Entities;

public sealed class PuntoRed : BaseEntity
{
    public string CodigoPunto { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal Latitud { get; set; }
    public decimal Longitud { get; set; }
    public string TipoPunto { get; set; } = "Paradero"; // Paradero, EstacionTransferencia
    public string? ZonaSector { get; set; }

    /// <summary>
    /// Equivale al <c>EsPuntoTransferencia</c> de la Propuesta: <c>true</c> cuando el
    /// paradero permite transbordar entre líneas. Solo en estos puntos se acepta el
    /// viaje de 1 transbordo con tarifa integrada (ver
    /// <see cref="PlanificacionViaje.CostoTotalTarifa"/>).
    /// </summary>
    public bool? PermiteTransbordo { get; set; }
    public int? CapacidadAndenes { get; set; }
    public bool? TieneControlManual { get; set; }
}
