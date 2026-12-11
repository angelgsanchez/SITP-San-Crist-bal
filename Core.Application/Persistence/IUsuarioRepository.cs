using Core.Domain.Entities;

namespace Core.Application.Persistence;

/// <summary>
/// Consultas de usuarios. Nunca se exponen PasswordHash ni PasswordSalt:
/// las credenciales jamás salen de esta frontera.
/// </summary>
public interface IUsuarioRepository
{
    /// <summary>Busca el usuario por su código (login).</summary>
    Task<Usuario?> FindByCodigoAsync(string codigoUsuario, CancellationToken cancellationToken = default);

    /// <summary>Listado de usuarios ordenado por código.</summary>
    Task<IReadOnlyList<Usuario>> ListOrderedByCodigoAsync(CancellationToken cancellationToken = default);

    /// <summary>Mapa Id → código de usuario, para rotular la bitácora de incidencias.</summary>
    Task<IReadOnlyDictionary<Guid, string>> GetCodigoByIdAsync(CancellationToken cancellationToken = default);

    /// <summary>Código de un usuario concreto (reportante de una incidencia).</summary>
    Task<string?> GetCodigoAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Ruta asignada al conductor. Es la base de la regla RBAC que impide
    /// a un Driver reportar incidencias sobre una línea que no es la suya.
    /// </summary>
    Task<Guid?> GetRutaAsignadaAsync(Guid usuarioId, CancellationToken cancellationToken = default);
}
