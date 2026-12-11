using Core.Application.Dtos;
using Core.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Api.Controllers;

/// <summary>
/// Catálogo maestro de líneas. Matriz RBAC (Fase 3 / Propuesta Sección 2):
/// cualquier rol autenticado consulta; Dispatcher y Admin crean y editan;
/// solo Admin elimina.
/// </summary>
[Route("api/v1/rutas")]
[Authorize]
public sealed class RutasController : ApiControllerBase
{
    private readonly IRutaService _rutaService;

    public RutasController(IRutaService rutaService)
    {
        _rutaService = rutaService;
    }

    /// <summary>Catálogo maestro de líneas del SITP (todas las rutas).</summary>
    /// <remarks>Cualquier rol autenticado puede consultar.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RutaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RutaDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await _rutaService.GetAllAsync(cancellationToken));

    /// <summary>Detalle de una línea por su identificador.</summary>
    /// <param name="id">Identificador GUID de la ruta.</param>
    /// <response code="404">No existe una ruta con ese id.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(RutaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RutaDto>> GetById(Guid id, CancellationToken cancellationToken)
        => Ok(await _rutaService.GetByIdAsync(id, cancellationToken));

    /// <summary>Alta de una nueva línea de transporte.</summary>
    /// <remarks>
    /// Solo <c>Admin</c> o <c>Dispatcher</c>. El código de ruta debe ser único
    /// y contener solo mayúsculas, números y guiones (ej. <c>T01-PARAMILLO</c>).
    /// </remarks>
    /// <response code="201">Línea creada; devuelve la ubicación en <c>Location</c>.</response>
    /// <response code="400">Datos inválidos o código de ruta duplicado.</response>
    /// <response code="403">El rol autenticado no está autorizado.</response>
    [HttpPost]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(RutaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RutaDto>> Create(
        [FromBody] CrearRutaRequest request,
        CancellationToken cancellationToken)
    {
        var creada = await _rutaService.CreateAsync(request, ClientIp, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    /// <summary>Modificación parcial de una línea existente (nombre, tarifa, frecuencia y estado).</summary>
    /// <param name="id">Identificador GUID de la ruta a actualizar.</param>
    /// <param name="request">Nuevos valores de nombre comercial, tarifa, frecuencia y estado activo.</param>
    /// <remarks>Solo <c>Admin</c> o <c>Dispatcher</c>.</remarks>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(RutaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RutaDto>> Update(
        Guid id,
        [FromBody] ActualizarRutaRequest request,
        CancellationToken cancellationToken)
        => Ok(await _rutaService.UpdateAsync(id, request, ClientIp, cancellationToken));

    /// <summary>Solo Admin puede eliminar; un Driver o Dispatcher recibe 403.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _rutaService.DeleteAsync(id, ClientIp, cancellationToken);
        return NoContent();
    }
}
