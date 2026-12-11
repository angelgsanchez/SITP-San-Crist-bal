using Core.Domain.Enums;

namespace Core.Domain.Entities;

/// <summary>
/// Registro de una consulta al planificador origen-destino y del trayecto asociado
/// (Propuesta Sección 3.5). Sustenta los KPIs de tiempo real.
/// </summary>
public sealed class PlanificacionViaje : BaseEntity
{
    /// <summary>Índice único natural: "TRIP-20261204-0001".</summary>
    public string CodigoTicketConsulta { get; set; } = string.Empty;

    public Guid UsuarioId { get; set; }
    public Guid ParaderoOrigenId { get; set; }
    public Guid ParaderoDestinoId { get; set; }
    public Guid RutaAsignadaId { get; set; }
    public Guid FranjaHorariaId { get; set; }

    /// <summary>
    /// Tiempo total estimado por el planificador, en minutos, ya con el
    /// <c>FranjaHoraria.FactorMultiplicadorTrafico</c> aplicado. Es la referencia
    /// contra la que se mide el tiempo real en el KPI MAPE.
    /// </summary>
    public int TiempoEstimadoTotalMin { get; set; }

    /// <summary>
    /// Costo del trayecto (Propuesta, Regla de cálculo de tarifa):
    /// <list type="bullet">
    /// <item><b>Viaje directo</b> (0 transbordos): <c>CostoTotalTarifa = TarifaBase₁</c></item>
    /// <item><b>Viaje multimodal</b> (1 transbordo válido en un paradero con
    /// <see cref="PuntoRed.PermiteTransbordo"/>): tarifa integrada con descuento del
    /// 50% en el segundo abordaje, <c>CostoTotalTarifa = TarifaBase₁ + 0.50 × TarifaBase₂</c>.</item>
    /// </list>
    /// El motor de enrutamiento solo admite 0 o 1 transbordo, y este último exige
    /// paradero de transferencia; si no, se interrumpe la planificación.
    /// </summary>
    public decimal CostoTotalTarifa { get; set; }

    /// <summary>Calculado → EnCurso → Completado | Cancelado.</summary>
    public EstadoPlanificacion Estado { get; set; } = EstadoPlanificacion.Calculado;

    /// <summary>Marca temporal (UTC) en que el pasajero inicia el trayecto.</summary>
    public DateTime? IniciadoAtUtc { get; set; }

    /// <summary>
    /// Marca temporal (UTC) en que el pasajero finaliza el trayecto. De aquí sale el
    /// <b>tiempo real sin GPS</b> del KPI MAPE:
    /// <c>tiempoRealMin = CompletedAtUtc − IniciadoAtUtc</c>, comparado contra
    /// <see cref="TiempoEstimadoTotalMin"/>. Desviación objetivo: ≤ 15% por franja horaria.
    /// </summary>
    public DateTime? CompletedAtUtc { get; set; }
}
