using RA1.Api.Arranque;
using RA1.Api.Documentacion;
using RA1.Api.Errores;
using RA1.Api.Mcp;
using RA1.Api.Seguridad;
using RA1.Infrastructure;
using RA1.Infrastructure.Opciones;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Patrón Options: cada sección de appsettings.json se valida al arrancar,
// así un valor mal escrito falla aquí y no en mitad de una petición.
builder.Services.AddOptions<PersistenciaOptions>()
    .Bind(builder.Configuration.GetSection(PersistenciaOptions.Seccion))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<ImportacionOptions>()
    .Bind(builder.Configuration.GetSection(ImportacionOptions.Seccion))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<McpOptions>()
    .Bind(builder.Configuration.GetSection(McpOptions.Seccion))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<LlmOptions>()
    .Bind(builder.Configuration.GetSection(LlmOptions.Seccion))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.Seccion))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<AdminInicialOptions>()
    .Bind(builder.Configuration.GetSection(AdminInicialOptions.Seccion))
    .ValidateDataAnnotations().ValidateOnStart();

// Seguridad: generación y validación de tokens JWT.
builder.Services.AddAutenticacionJwt();

builder.Services.AddControllers();
builder.Services.AddPersistencia(builder.Configuration);

// Cliente MCP: un único proceso servidor para toda la API.
builder.Services.AddSingleton<ClienteMcp>();
builder.Services.AddSingleton<IEnrutadorConsultas, EnrutadorReglas>();

// Errores: cualquier fallo se devuelve como ProblemDetails (JSON estándar).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepciones>();

// Documentación OpenAPI con el esquema Bearer; se prueba desde /scalar.
builder.Services.AddOpenApi(opciones => opciones.AddDocumentTransformer<EsquemaBearerTransformer>());

var app = builder.Build();

await app.AplicarMigracionesAsync();
await app.SembrarAdminAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(opciones => opciones
        .WithTitle("RA1 · API de videojuegos")
        .AddPreferredSecuritySchemes(EsquemaBearerTransformer.Esquema));
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
