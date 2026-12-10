using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using RA1.Contracts;
using RA1.Domain.Entidades;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Seguridad;

/// <summary>
/// Genera el token JWT que recibe el cliente al iniciar sesión, firmado con HMAC-SHA256.
/// Emisor, audiencia, clave y minutos de validez salen de la sección Jwt (patrón Options).
/// </summary>
public class TokenService(IOptions<JwtOptions> opciones)
{
    private readonly JwtOptions _jwt = opciones.Value;

    public TokenResponse Generar(Usuario usuario)
    {
        var ahora = DateTime.UtcNow;
        var expira = ahora.AddMinutes(_jwt.MinutosValidez);
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Clave));

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _jwt.Emisor,
            Audience = _jwt.Audiencia,
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = expira,
            Claims = new Dictionary<string, object>
            {
                ["sub"] = usuario.Id.ToString(),
                ["name"] = usuario.NombreUsuario,
                ["role"] = usuario.Rol
            },
            SigningCredentials = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256)
        });

        return new TokenResponse(token, expira, usuario.NombreUsuario, usuario.Rol);
    }
}
