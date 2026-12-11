using Core.Application.Dtos;
using Core.Application.Persistence;
using Core.Application.Security;
using FluentValidation;

namespace Core.Application.Services;

/// <summary>
/// Autenticación stateless: no guarda sesiones en memoria; solo verifica el hash
/// y firma el token (Fase 3, pipeline paso 1 y 2).
/// La lectura de credenciales queda encapsulada en <see cref="IUsuarioRepository"/>,
/// de modo que esta capa no conoce EF Core (Arquitectura Onion / DIP).
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _tokenGenerator;
    private readonly IValidator<LoginRequest> _validator;

    public AuthService(
        IUsuarioRepository usuarios,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator tokenGenerator,
        IValidator<LoginRequest> validator)
    {
        _usuarios = usuarios;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _validator = validator;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        // (3) Inspector de carga: forma del DTO validada por FluentValidation.
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        // Lectura sin seguimiento: no se va a modificar el usuario.
        var usuario = await _usuarios.FindByCodigoAsync(request.CodigoUsuario, cancellationToken);

        // Mismo mensaje para "no existe" y "contraseña incorrecta": no se filtra la existencia.
        if (usuario is null || !usuario.Activo)
        {
            throw new UnauthorizedAccessException("Código de usuario o contraseña incorrectos.");
        }

        // (4) Jefe de sala: el servicio valida el estado real en BD contra el hash.
        if (!_passwordHasher.Verify(request.Password, usuario.PasswordHash, usuario.PasswordSalt))
        {
            throw new UnauthorizedAccessException("Código de usuario o contraseña incorrectos.");
        }

        var (token, expiresAtUtc) = _tokenGenerator.Generate(usuario);

        return new AuthResponse(
            token,
            usuario.CodigoUsuario,
            usuario.NombreCompleto,
            usuario.Rol.ToString(),
            expiresAtUtc);
    }
}
