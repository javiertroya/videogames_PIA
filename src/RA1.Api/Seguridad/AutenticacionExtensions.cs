using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using RA1.Domain.Entidades;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Seguridad;

public static class AutenticacionExtensions
{
    /// <summary>Política para los endpoints que solo puede usar un administrador.</summary>
    public const string PoliticaAdmin = "Admin";

    /// <summary>
    /// Configura la validación del token JWT (emisor, audiencia, firma y caducidad)
    /// con los mismos valores que usa TokenService para generarlo.
    /// </summary>
    public static IServiceCollection AddAutenticacionJwt(this IServiceCollection services)
    {
        services.AddSingleton<TokenService>();
        services.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                // Conserva los nombres de los claims tal cual (sub, name, role).
                bearer.MapInboundClaims = false;

                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Value.Emisor,
                    ValidateAudience = true,
                    ValidAudience = jwt.Value.Audiencia,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Clave)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "name",
                    RoleClaimType = "role"
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(PoliticaAdmin, politica => politica.RequireRole(Roles.Admin));

        return services;
    }
}
