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
    public bool? PermiteTransbordo { get; set; }
    public int? CapacidadAndenes { get; set; }
    public bool? TieneControlManual { get; set; }
}
