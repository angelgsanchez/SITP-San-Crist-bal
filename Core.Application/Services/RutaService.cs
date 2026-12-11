using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Domain.Entities;
using FluentValidation;

namespace Core.Application.Services;

/// <summary>
/// Catálogo de líneas. Combina la doble validación de Fase 3:
/// FluentValidation para la forma del DTO y este servicio para el estado en BD
/// (códigos duplicados, existencia de la entidad).
/// La persistencia queda encapsulada en <see cref="IRutaRepository"/> y
/// <see cref="IUnitOfWork"/>, sin referencia a EF Core en esta capa.
/// </summary>
public sealed class RutaService : IRutaService
{
    private readonly IRutaRepository _rutas;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CrearRutaRequest> _crearValidator;
    private readonly IValidator<ActualizarRutaRequest> _actualizarValidator;

    public RutaService(
        IRutaRepository rutas,
        IUnitOfWork unitOfWork,
        IValidator<CrearRutaRequest> crearValidator,
        IValidator<ActualizarRutaRequest> actualizarValidator)
    {
        _rutas = rutas;
        _unitOfWork = unitOfWork;
        _crearValidator = crearValidator;
        _actualizarValidator = actualizarValidator;
    }

    public async Task<IReadOnlyList<RutaDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rutas = await _rutas.ListOrderedByCodigoAsync(cancellationToken);

        return rutas.Select(Map).ToList();
    }

    public async Task<RutaDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ruta = await _rutas.FindAsync(id, cancellationToken);

        return ruta is null
            ? throw new KeyNotFoundException($"No existe una ruta con identificador {id}.")
            : Map(ruta);
    }

    public async Task<RutaDto> CreateAsync(
        CrearRutaRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await _crearValidator.ValidateAndThrowAsync(request, cancellationToken);

        // Estado en BD: el código debe ser único.
        if (await _rutas.ExistsCodigoAsync(request.CodigoRuta, cancellationToken))
        {
            throw new InvalidOperationException($"Ya existe una ruta con el código {request.CodigoRuta}.");
        }

        var ruta = new RutaTransporte
        {
            CodigoRuta = request.CodigoRuta.ToUpperInvariant(),
            NombreComercial = request.NombreComercial,
            TipoServicio = request.TipoServicio,
            TarifaBase = request.TarifaBase,
            FrecuenciaMinutos = request.FrecuenciaMinutos,
            Activa = true
        };

        await _rutas.AddAsync(ruta, cancellationToken);
        _unitOfWork.AddAuditLog(AuditLogger.Create(
            nameof(RutaTransporte),
            ruta.Id.ToString(),
            "CREATE",
            new { ruta.CodigoRuta, ruta.NombreComercial, ruta.TipoServicio, ruta.TarifaBase, ruta.FrecuenciaMinutos },
            ipAddress));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(ruta);
    }

    public async Task<RutaDto> UpdateAsync(
        Guid id,
        ActualizarRutaRequest request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        await _actualizarValidator.ValidateAndThrowAsync(request, cancellationToken);

        var ruta = await _rutas.FindForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe una ruta con identificador {id}.");

        ruta.NombreComercial = request.NombreComercial;
        ruta.TarifaBase = request.TarifaBase;
        ruta.FrecuenciaMinutos = request.FrecuenciaMinutos;
        ruta.Activa = request.Activa;
        ruta.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.AddAuditLog(AuditLogger.Create(
            nameof(RutaTransporte),
            ruta.Id.ToString(),
            "UPDATE",
            new { ruta.NombreComercial, ruta.TarifaBase, ruta.FrecuenciaMinutos, ruta.Activa },
            ipAddress));

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(ruta);
    }

    public async Task DeleteAsync(Guid id, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var ruta = await _rutas.FindForUpdateAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No existe una ruta con identificador {id}.");

        if (await _rutas.HasOpenIncidentsAsync(id, cancellationToken))
        {
            throw new InvalidOperationException(
                "No se puede eliminar una ruta con incidencias sin resolver. Resuélvalas primero.");
        }

        // Borrado lógico: nunca se elimina la fila.
        ruta.IsDeleted = true;
        ruta.UpdatedAtUtc = DateTime.UtcNow;

        _unitOfWork.AddAuditLog(AuditLogger.Create(
            nameof(RutaTransporte),
            ruta.Id.ToString(),
            "DELETE",
            new { ruta.CodigoRuta, Motivo = "Borrado lógico" },
            ipAddress));

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static RutaDto Map(RutaTransporte ruta) => new(
        ruta.Id,
        ruta.CodigoRuta,
        ruta.NombreComercial,
        ruta.TipoServicio.ToString(),
        ruta.TarifaBase,
        ruta.FrecuenciaMinutos,
        ruta.Activa,
        ruta.TieneIncidente,
        ruta.TipoAlertaActiva?.ToString(),
        ruta.MinutosRetraso,
        ruta.RutaAlternativaId);
}
