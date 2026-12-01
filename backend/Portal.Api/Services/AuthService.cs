using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Portal.Api.Data;
using Portal.Api.Dtos;
using Portal.Api.Models;

namespace Portal.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly JwtOptions _jwt;

    public AuthService(AppDbContext db, IPasswordHasher<Usuario> hasher, JwtOptions jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    public ServiceResult<AuthResponse> Register(RegistroRequest request)
    {
        var error = InputValidation.Errores(request);
        if (error is not null)
            return ServiceResult<AuthResponse>.Fail(StatusCodes.Status400BadRequest, error);

        var correo = request.Correo.Trim().ToLowerInvariant();
        if (_db.Usuarios.Any(u => u.Correo == correo))
            return ServiceResult<AuthResponse>.Fail(StatusCodes.Status409Conflict, "Ya existe una cuenta con ese correo.");

        var usuario = new Usuario
        {
            Nombre = request.Nombre.Trim(),
            Correo = correo,
            Rol = Roles.Usuario,
            FechaRegistro = DateTime.UtcNow
        };
        usuario.PasswordHash = _hasher.HashPassword(usuario, request.Password);
        _db.Usuarios.Add(usuario);
        _db.SaveChanges();

        return ServiceResult<AuthResponse>.Success(TokenFor(usuario), StatusCodes.Status201Created);
    }

    public ServiceResult<AuthResponse> Login(LoginRequest request)
    {
        var error = InputValidation.Errores(request);
        if (error is not null)
            return ServiceResult<AuthResponse>.Fail(StatusCodes.Status400BadRequest, error);

        var correo = request.Correo.Trim().ToLowerInvariant();
        var usuario = _db.Usuarios.FirstOrDefault(u => u.Correo == correo);
        if (usuario is null ||
            _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
        {
            return ServiceResult<AuthResponse>.Fail(StatusCodes.Status401Unauthorized, Mensajes.CredencialesInvalidas);
        }

        return ServiceResult<AuthResponse>.Success(TokenFor(usuario));
    }

    public PerfilResponse? GetPerfil(int userId)
    {
        var usuario = _db.Usuarios.AsNoTracking().FirstOrDefault(u => u.Id == userId);
        if (usuario is null)
            return null;

        return new PerfilResponse(usuario.Id, usuario.Nombre, usuario.Correo, usuario.Rol, usuario.FechaRegistro);
    }

    public ServiceResult<AuthResponse> UpdatePerfil(int userId, PerfilUpdateRequest request)
    {
        var error = InputValidation.Errores(request);
        if (error is not null)
            return ServiceResult<AuthResponse>.Fail(StatusCodes.Status400BadRequest, error);

        var usuario = _db.Usuarios.FirstOrDefault(u => u.Id == userId);
        if (usuario is null)
            return ServiceResult<AuthResponse>.Fail(StatusCodes.Status404NotFound, "Usuario no encontrado.");

        var quiereCambiarClave = !string.IsNullOrEmpty(request.PasswordNueva);
        if (quiereCambiarClave)
        {
            if (request.PasswordNueva!.Length < 8)
                return ServiceResult<AuthResponse>.Fail(StatusCodes.Status400BadRequest, "La contraseña debe tener al menos 8 caracteres.");

            if (string.IsNullOrEmpty(request.PasswordActual) ||
                _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, request.PasswordActual) == PasswordVerificationResult.Failed)
            {
                return ServiceResult<AuthResponse>.Fail(StatusCodes.Status400BadRequest, "La contraseña actual no es correcta.");
            }

            usuario.PasswordHash = _hasher.HashPassword(usuario, request.PasswordNueva);
        }

        usuario.Nombre = request.Nombre.Trim();
        _db.SaveChanges();
        return ServiceResult<AuthResponse>.Success(TokenFor(usuario));
    }

    private AuthResponse TokenFor(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(_jwt.Secret) || Encoding.UTF8.GetByteCount(_jwt.Secret) < 32)
            throw new InvalidOperationException("JWT_SECRET debe estar definido y tener al menos 32 caracteres.");

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Correo),
            new("name", usuario.Nombre),
            new("role", usuario.Rol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: JwtOptions.Issuer,
            audience: JwtOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        var written = new JwtSecurityTokenHandler().WriteToken(token);
        return new AuthResponse(written, usuario.Nombre, usuario.Correo, usuario.Rol);
    }
}
