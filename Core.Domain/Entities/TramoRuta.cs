using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Entities;

public sealed class TramoRuta : BaseEntity
{
    public Guid RutaId { get; set; }
    public Guid PuntoOrigenId { get; set; }
    public Guid PuntoDestinoId { get; set; }
    public int OrdenSecuencia { get; set; }
    public decimal DistanciaKm { get; set; }
    public int TiempoBaseMinutos { get; set; }
}
