using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers;

/// <summary>
/// Módulo de incidencias y desvíos (Fase 3 / Propuesta Sección 2).
///
/// Matriz RBAC:
///   · Driver    → reporta desvíos SOLO sobre su ruta asignada.
///   · Dispatcher→ reporta, verifica y cierra incidencias de sus líneas.
///   · Admin     → acceso total.
///   · Passenger → recibe HTTP 403 al intentar reportar (POST) o verificar (PUT).
/// </summary>
[Route("api/v1/incidencias")]
[Authorize]
public sealed class IncidenciasController : ApiControllerBase
{
    private readonly IIncidenciaService _incidenciaService;

    public IncidenciasController(IIncidenciaService incidenciaService)
    {
        _incidenciaService = incidenciaService;
    }

    /// <summary>Listado de todas las incidencias vial reportadas.</summary>
    /// <remarks>Cualquier rol autenticado puede consultar (no solo Admin).</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<IncidenciaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<IncidenciaDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _incidenciaService.GetAllAsync(cancellationToken));

    /// <summary>Detalle de una incidencia por su identificador.</summary>
    /// <param name="id">Identificador GUID de la incidencia.</param>
    /// <response code="404">No existe una incidencia con ese id.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IncidenciaDto>> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await _incidenciaService.GetByIdAsync(id, cancellationToken));

    /// <summary>
    /// Reporte de desvío temporal por atasco. Un Passenger autenticado recibe
    /// HTTP 403 Forbidden desde la capa de autorización, sin llegar al servicio.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Driver,Dispatcher")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IncidenciaDto>> Reportar(
        [FromBody] CrearIncidenciaRequest request,
        CancellationToken cancellationToken)
    {
        var creada = await _incidenciaService.ReportarAsync(
            request,
            CurrentUserId,
            CurrentRole,
            ClientIp,
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    /// <summary>Verifica formalmente el reporte y recalcula los tiempos de la ruta.</summary>
    /// <param name="id">Identificador GUID de la incidencia.</param>
    /// <remarks>Solo <c>Admin</c> o <c>Dispatcher</c>; un <c>Driver</c> o <c>Passenger</c> recibe HTTP 403.</remarks>
    [HttpPut("{id:guid}/verificar")]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IncidenciaDto>> Verificar(Guid id, CancellationToken cancellationToken)
        => Ok(await _incidenciaService.VerificarAsync(id, CurrentUserId, ClientIp, cancellationToken));

    /// <summary>Cierra la incidencia y restablece el paso normal de la ruta.</summary>
    /// <param name="id">Identificador GUID de la incidencia.</param>
    /// <remarks>Solo <c>Admin</c> o <c>Dispatcher</c>.</remarks>
    [HttpPut("{id:guid}/resolver")]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(IncidenciaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IncidenciaDto>> Resolver(Guid id, CancellationToken cancellationToken)
        => Ok(await _incidenciaService.ResolverAsync(id, CurrentUserId, ClientIp, cancellationToken));
}
