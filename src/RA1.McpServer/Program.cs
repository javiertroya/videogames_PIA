using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RA1.Infrastructure;
using RA1.Infrastructure.Opciones;
using RA1.McpServer.Herramientas;

// Servidor MCP (stdio). La API lo lanza como proceso hijo y le pide ejecutar herramientas
// sobre los juegos guardados en la persistencia activa.

// El directorio base es el del ejecutable: así encuentra su appsettings.json aunque
// la API lo arranque desde otra carpeta.
var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

// En stdio la salida estándar es el canal del protocolo: todos los logs van a stderr.
builder.Logging.ClearProviders();
builder.Logging.AddConsole(opciones => opciones.LogToStandardErrorThreshold = LogLevel.Trace);

// Misma configuración que la API; las variables de entorno tienen prioridad sobre appsettings.json.
builder.Services.AddOptions<PersistenciaOptions>()
    .Bind(builder.Configuration.GetSection(PersistenciaOptions.Seccion))
    .PostConfigure(opciones => opciones.RutaXmlMemoria =
        Path.GetFullPath(opciones.RutaXmlMemoria, AppContext.BaseDirectory))
    .ValidateDataAnnotations().ValidateOnStart();

builder.Services.AddPersistencia(builder.Configuration);
builder.Services.AddScoped<ConsultaVideojuegos>();

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
