using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace RA1.Api.Documentacion;

/// <summary>
/// Añade al documento OpenAPI el esquema de seguridad Bearer, para poder pegar el token
/// JWT en Scalar y probar los endpoints protegidos.
/// </summary>
public class EsquemaBearerTransformer : IOpenApiDocumentTransformer
{
    public const string Esquema = "Bearer";

    public Task TransformAsync(OpenApiDocument documento, OpenApiDocumentTransformerContext contexto, CancellationToken ct)
    {
        documento.Info.Title = "RA1 · API de videojuegos de PS4";

        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        documento.Components.SecuritySchemes[Esquema] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token que devuelve POST /api/auth/login."
        };

        documento.Security ??= [];
        documento.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(Esquema, documento)] = []
        });

        return Task.CompletedTask;
    }
}
