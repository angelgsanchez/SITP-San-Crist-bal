using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Domain.Entities;

namespace Core.Application.Services;

public interface ICatalogoService
{
    Task<IReadOnlyList<PuntoRedDto>> GetPuntosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FranjaHorariaDto>> GetFranjasAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UsuarioDto>> GetUsuariosAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Catálogos de solo lectura. Consume los repositorios específicos
/// (<see cref="ICatalogoRepository"/> / <see cref="IUsuarioRepository"/>),
/// cuyas implementaciones en Infrastructure sirven las consultas con .AsNoTracking().
/// </summary>
public sealed class CatalogoService : ICatalogoService
{
    private readonly ICatalogoRepository _catalogo;
    private readonly IUsuarioRepository _usuarios;

    public CatalogoService(
        ICatalogoRepository catalogo,
        IUsuarioRepository usuarios)
    {
        _catalogo = catalogo;
        _usuarios = usuarios;
    }

    public async Task<IReadOnlyList<PuntoRedDto>> GetPuntosAsync(CancellationToken cancellationToken = default)
    {
        var puntos = await _catalogo.ListPuntosOrderedByCodigoAsync(cancellationToken);

        return puntos.Select(p => new PuntoRedDto(
            p.Id,
            p.CodigoPunto,
            p.Nombre,
            p.Latitud,
            p.Longitud,
            p.TipoPunto,
            p.ZonaSector,
            p.PermiteTransbordo,
            p.CapacidadAndenes,
            p.TieneControlManual)).ToList();
    }

    public async Task<IReadOnlyList<FranjaHorariaDto>> GetFranjasAsync(CancellationToken cancellationToken = default)
    {
        var franjas = await _catalogo.ListFranjasOrderedByHoraAsync(cancellationToken);

        return franjas.Select(f => new FranjaHorariaDto(
            f.Id,
            f.CodigoFranja,
            f.HoraInicio,
            f.HoraFin,
            f.FactorMultiplicadorTrafico)).ToList();
    }

    public async Task<IReadOnlyList<UsuarioDto>> GetUsuariosAsync(CancellationToken cancellationToken = default)
    {
        // Nunca se seleccionan PasswordHash / PasswordSalt.
        var usuarios = await _usuarios.ListOrderedByCodigoAsync(cancellationToken);

        return usuarios.Select(u => new UsuarioDto(
            u.Id,
            u.CodigoUsuario,
            u.NombreCompleto,
            u.Rol.ToString(),
            u.CodigoLicencia,
            u.RutaAsignadaId,
            u.Activo,
            u.CreatedAtUtc)).ToList();
    }
}
