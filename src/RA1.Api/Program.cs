using RA1.Infrastructure;
using RA1.Infrastructure.Opciones;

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
// JwtOptions se registra en la fase 3, junto con la autenticación JWT.

builder.Services.AddControllers();
builder.Services.AddPersistencia(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
