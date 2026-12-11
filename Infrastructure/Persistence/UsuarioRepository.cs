using Core.Application.Persistence;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

/// <summary>
/// Implementación EF Core de <see cref="IUsuarioRepository"/>.
/// Las consultas proyectan solo las columnas necesarias: nunca se
/// seleccionan PasswordHash ni PasswordSalt.
/// </summary>
public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> FindByCodigoAsync(string codigoUsuario, CancellationToken cancellationToken = default)
        => _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.CodigoUsuario == codigoUsuario, cancellationToken);

    public async Task<IReadOnlyList<Usuario>> ListOrderedByCodigoAsync(CancellationToken cancellationToken = default)
        => await _context.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.CodigoUsuario)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, string>> GetCodigoByIdAsync(CancellationToken cancellationToken = default)
        => await _context.Usuarios
            .AsNoTracking()
            .ToDictionaryAsync(u => u.Id, u => u.CodigoUsuario, cancellationToken);

    public Task<string?> GetCodigoAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => u.CodigoUsuario)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Guid?> GetRutaAsignadaAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        => _context.Usuarios
            .AsNoTracking()
            .Where(u => u.Id == usuarioId)
            .Select(u => u.RutaAsignadaId)
            .FirstOrDefaultAsync(cancellationToken);
}
