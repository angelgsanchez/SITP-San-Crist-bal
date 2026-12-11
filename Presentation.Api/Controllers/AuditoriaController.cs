using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers;

/// <summary>
/// Bitácora transaccional (AuditLog). Acceso exclusivo del rol Admin,
/// conforme a la matriz de permisos de la Propuesta Sección 2.
/// </summary>
[Route("api/v1/auditoria")]
[Authorize(Roles = "Admin")]
public sealed class AuditoriaController : ApiControllerBase
{
    private readonly IAuditoriaService _auditoriaService;

    public AuditoriaController(IAuditoriaService auditoriaService)
    {
        _auditoriaService = auditoriaService;
    }

    /// <summary>Listado completo de la bitácora de auditoría.</summary>
    /// <remarks>Solo el rol <c>Admin</c>. Cualquier otro rol recibe HTTP 403.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _auditoriaService.GetAllAsync(cancellationToken));

    /// <summary>Filtra la bitácora por el nombre de la entidad afectada.</summary>
    /// <param name="entityName">Nombre de la entidad: <c>RutaTransporte</c>, <c>IncidenciaVial</c>, <c>Usuario</c>, <c>PuntoRed</c>…</param>
    [HttpGet("entidad/{entityName}")]
    [ProducesResponseType(typeof(IReadOnlyList<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<AuditLogDto>>> GetByEntity(
        string entityName,
        CancellationToken cancellationToken)
        => Ok(await _auditoriaService.GetByEntityAsync(entityName, cancellationToken));
}
