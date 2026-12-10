using Microsoft.Extensions.Options;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Mcp;

/// <summary>
/// Cliente MCP de la API. Arranca RA1.McpServer como proceso hijo (stdio) la primera vez que
/// se necesita, mantiene la sesión abierta y la cierra al parar la API.
/// </summary>
public sealed class ClienteMcp(
    IOptions<McpOptions> mcp,
    IOptions<PersistenciaOptions> persistencia,
    IConfiguration configuracion,
    IHostEnvironment entorno,
    ILogger<ClienteMcp> logger) : IAsyncDisposable
{
    private readonly SemaphoreSlim _semaforo = new(1, 1);
    private McpClient? _cliente;

    /// <summary>Herramientas que ofrece el servidor MCP.</summary>
    public async Task<IReadOnlyList<McpClientTool>> ListarHerramientasAsync(CancellationToken ct = default) =>
        [.. await EjecutarAsync(c => c.ListToolsAsync(cancellationToken: ct).AsTask(), ct)];

    /// <summary>Ejecuta una herramienta y devuelve su respuesta en texto.</summary>
    public async Task<string> LlamarHerramientaAsync(
        string nombre, IReadOnlyDictionary<string, object?> argumentos, CancellationToken ct = default)
    {
        var resultado = await EjecutarAsync(
            c => c.CallToolAsync(nombre, argumentos, cancellationToken: ct).AsTask(), ct);

        var texto = string.Join('\n', resultado.Content.OfType<TextContentBlock>().Select(b => b.Text));
        return resultado.IsError == true
            ? throw new InvalidOperationException($"La herramienta {nombre} ha fallado: {texto}")
            : texto;
    }

    private async Task<T> EjecutarAsync<T>(Func<McpClient, Task<T>> operacion, CancellationToken ct)
    {
        var cliente = await ConectarAsync(ct);
        try
        {
            return await operacion(cliente);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
        {
            // El proceso del servidor se ha cerrado: se vuelve a arrancar y se reintenta una vez.
            logger.LogWarning(ex, "Se ha perdido la conexión con el servidor MCP; se reinicia.");
            await DescartarAsync(cliente);
            return await operacion(await ConectarAsync(ct));
        }
    }

    private async Task<McpClient> ConectarAsync(CancellationToken ct)
    {
        await _semaforo.WaitAsync(ct);
        try
        {
            return _cliente ??= await McpClient.CreateAsync(CrearTransporte(), cancellationToken: ct);
        }
        finally
        {
            _semaforo.Release();
        }
    }

    private StdioClientTransport CrearTransporte()
    {
        var ruta = Path.GetFullPath(mcp.Value.RutaServidor, entorno.ContentRootPath);
        if (!File.Exists(ruta))
            throw new FileNotFoundException($"No se encuentra el servidor MCP en {ruta}. Compila la solución completa.");

        // Un .dll se lanza con dotnet (así funcionará también en Docker); un .exe, directamente.
        var esDll = Path.GetExtension(ruta).Equals(".dll", StringComparison.OrdinalIgnoreCase);

        return new StdioClientTransport(new StdioClientTransportOptions
        {
            Name = "RA1.McpServer",
            Command = esDll ? "dotnet" : ruta,
            Arguments = esDll ? [ruta] : [],
            WorkingDirectory = Path.GetDirectoryName(ruta),
            // El servidor usa exactamente la misma persistencia que la API.
            EnvironmentVariables = new Dictionary<string, string?>
            {
                ["ConnectionStrings__MySql"] = configuracion.GetConnectionString("MySql"),
                ["Persistencia__Modo"] = persistencia.Value.Modo,
                ["Persistencia__RutaXmlMemoria"] = Path.GetFullPath(persistencia.Value.RutaXmlMemoria),
                ["Logging__LogLevel__Default"] = "Warning"
            },
            StandardErrorLines = linea => logger.LogDebug("[Servidor MCP] {Linea}", linea)
        });
    }

    private async Task DescartarAsync(McpClient cliente)
    {
        await _semaforo.WaitAsync();
        try
        {
            // Otra petición puede haberlo reiniciado ya.
            if (!ReferenceEquals(_cliente, cliente)) return;
            _cliente = null;
        }
        finally
        {
            _semaforo.Release();
        }

        await cliente.DisposeAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_cliente is not null)
            await _cliente.DisposeAsync();
        _semaforo.Dispose();
    }
}
