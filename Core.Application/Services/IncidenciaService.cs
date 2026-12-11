using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Domain.Entities;
using Core.Domain.Enums;
using FluentValidation;
using System.Security.Claims;

namespace Core.Application.Services;

/// <summary>
/// Flujo de desvío por atasco (Fase 3 / Propuesta Sección 4):
/// Reportada → Verificada → Resuelta, reflejado además en el estado operativo
/// denormalizado de la ruta afectada.
/// Toda la persistencia pasa por <see cref="IIncidenciaRepository"/>,
/// <see cref="IRutaRepository"/>, <see cref="IUsuarioRepository"/> e
/// <see cref="IUnitOfWork"/>: esta capa no referencia EF Core (DIP).
/// </summary>
public sealed class IncidenciaService : IIncidenciaService
{
    private readonly IIncidenciaRepository _incidencias;
    private readonly IRutaRepository _rutas;
    private readonly IUsuarioRepository _usuarios;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CrearIncidenciaRequest> _validator;

    public IncidenciaService(
        IIncidenciaRepository incidencias,
        IRutaRepository rutas,
        IUsuarioRepository usuarios,
        IUnitOfWork unitOfWork,
        IValidator<CrearIncidenciaRequest> validator)
    {
        _incidencias = incidencias;
        _rutas = rutas;
        _usuarios = usuarios;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IReadOnlyList<IncidenciaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var incidencias = await _incidencias.ListRecentAsync(cancellationToken);

        var reportantes = await _usuarios.GetCodigoByIdAsync(cancellationToken);

        return incidencias
            .Select(i => Map(i, reportantes.GetValueOrDefault(i.ReportedByUserId, "desconocido")))
            .ToList();
    }

    public async Task<IncidenciaDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var incidencia = await _incidencias.FindAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la incidencia {id}.");

        var reportante = await _usuarios.GetCodigoAsync(incidencia.ReportedByUserId, cancellationToken)
            ?? "desconocido";

        return Map(incidencia, reportante);
    }

    public async Task<IncidenciaDto> ReportarAsync(
        CrearIncidenciaRequest request,
        Guid usuarioId,
        RolUsuario rol,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        // (3) Inspector de carga: forma del DTO.
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        // (4) Jefe de sala: estado real en BD.
        if (rol is not (RolUsuario.Driver or RolUsuario.Dispatcher))
        {
            throw new UnauthorizedAccessException(
                $"El rol {rol} no puede reportar incidencias viales.");
        }

        var ruta = await _rutas.FindForUpdateAsync(request.RutaAfectadaId, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la ruta afectada {request.RutaAfectadaId}.");

        // Regla de la Propuesta: el Driver reporta sobre la línea que tiene asignada.
        if (rol == RolUsuario.Driver)
        {
            var asignada = await _usuarios.GetRutaAsignadaAsync(usuarioId, cancellationToken);

            if (asignada is null || asignada != ruta.Id)
            {
                throw new InvalidOperationException(
                    "Un Driver solo puede reportar incidencias sobre la ruta que tiene asignada.");
            }
        }

        if (await _incidencias.ExistsCodigoAsync(request.CodigoIncidencia, cancellationToken))
        {
            throw new InvalidOperationException(
                $"Ya existe una incidencia con el código {request.CodigoIncidencia}.");
        }

        // Control anti-spam: un solo reporte abierto (estado Reportada) por línea.
        if (await _incidencias.HasOpenReportOnRouteAsync(ruta.Id, cancellationToken))
        {
            throw new InvalidOperationException(
                "Ya existe una incidencia en estado Reportada sobre esta ruta. " +
                "Verifique o resuelva la reportada antes de abrir otra.");
        }

        var incidencia = new IncidenciaVial
        {
            CodigoIncidencia = request.CodigoIncidencia.ToUpperInvariant(),
            RutaAfectadaId = ruta.Id,
            ParaderoAfectadoId = request.ParaderoAfectadoId,
            ReportedByUserId = usuarioId,
            TipoAlerta = request.TipoAlerta,
            Descripcion = request.Descripcion,
            MinutosRetrasoAdicional = request.MinutosRetrasoAdicional,
            Estado = EstadoIncidencia.Reportada
        };

        await _incidencias.AddAsync(incidencia, cancellationToken);

        // Se refleja el estado operativo en la ruta: desvío activo y retraso estimado.
        ruta.TieneIncidente = true;
        ruta.TipoAlertaActiva = request.TipoAlerta;
        ruta.MinutosRetraso = request.MinutosRetrasoAdicional;
        ruta.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.AddAuditLog(AuditLogger.Create(
            nameof(IncidenciaVial),
            incidencia.Id.ToString(),
            "CREATE",
            new
            {
                incidencia.CodigoIncidencia,
                Ruta = ruta.CodigoRuta,
                incidencia.TipoAlerta,
                incidencia.MinutosRetrasoAdicional
            },
            ipAddress));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(incidencia, "self");
    }

    public async Task<IncidenciaDto> VerificarAsync(
        Guid id,
        Guid verificadorId,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var incidencia = await _incidencias.FindForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la incidencia {id}.");

        if (incidencia.Estado != EstadoIncidencia.Reportada)
        {
            throw new InvalidOperationException(
                $"Solo se puede verificar una incidencia en estado Reportada (actual: {incidencia.Estado}).");
        }

        incidencia.Estado = EstadoIncidencia.Verificada;
        incidencia.VerifiedByUserId = verificadorId;
        incidencia.VerifiedAtUtc = DateTime.UtcNow;
        incidencia.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.AddAuditLog(AuditLogger.Create(
            nameof(IncidenciaVial),
            incidencia.Id.ToString(),
            "UPDATE",
            new { incidencia.Estado, VerificadoPor = verificadorId },
            ipAddress));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<IncidenciaDto> ResolverAsync(
        Guid id,
        Guid resolutorId,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        var incidencia = await _incidencias.FindForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe la incidencia {id}.");

        if (incidencia.Estado == EstadoIncidencia.Resuelta)
        {
            throw new InvalidOperationException("La incidencia ya fue resuelta.");
        }

        incidencia.Estado = EstadoIncidencia.Resuelta;
        incidencia.ResolvedAtUtc = DateTime.UtcNow;
        incidencia.UpdatedAtUtc = DateTime.UtcNow;

        // Se restablece el paso normal en la ruta afectada.
        var ruta = await _rutas.FindForUpdateAsync(incidencia.RutaAfectadaId, cancellationToken);

        if (ruta is not null)
        {
            ruta.TieneIncidente = false;
            ruta.TipoAlertaActiva = null;
            ruta.MinutosRetraso = 0;
            ruta.UpdatedAtUtc = DateTime.UtcNow;
        }

        _unitOfWork.AddAuditLog(AuditLogger.Create(
            nameof(IncidenciaVial),
            incidencia.Id.ToString(),
            "UPDATE",
            new { incidencia.Estado, ResueltoPor = resolutorId, Ruta = ruta?.CodigoRuta },
            ipAddress));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    private static IncidenciaDto Map(IncidenciaVial i, string reportante) => new(
        i.Id,
        i.CodigoIncidencia,
        i.RutaAfectadaId,
        i.ParaderoAfectadoId,
        reportante,
        i.TipoAlerta.ToString(),
        i.Descripcion,
        i.MinutosRetrasoAdicional,
        i.Estado.ToString(),
        i.VerifiedByUserId,
        i.VerifiedAtUtc,
        i.ResolvedAtUtc,
        i.CreatedAtUtc);
}
