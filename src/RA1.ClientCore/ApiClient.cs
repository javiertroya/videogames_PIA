
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using RA1.Contracts;

namespace RA1.ClientCore;

/// <summary>
/// Cliente HTTP para comunicarse con RA1.Api.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly HttpClient _httpClient;
    private readonly AlmacenToken _almacenToken;

    public ApiClient(
        HttpClient httpClient,
        AlmacenToken almacenToken)
    {
        _httpClient = httpClient;
        _almacenToken = almacenToken;
    }

    // INICIO DE SESIÓN
    public async Task<TokenResponse> LoginAsync(
        LoginRequest solicitud,
        CancellationToken cancellationToken = default)
    {
        var respuesta = await EnviarYLeerAsync<TokenResponse>(
            HttpMethod.Post,
            Rutas.Login,
            solicitud,
            cancellationToken);

        _almacenToken.GuardarToken(respuesta.Token);

        return respuesta;
    }

    // REGISTRO
    public async Task<TokenResponse> RegistroAsync(
        RegistroRequest solicitud,
        CancellationToken cancellationToken = default)
    {
        var respuesta = await EnviarYLeerAsync<TokenResponse>(
            HttpMethod.Post,
            Rutas.Registro,
            solicitud,
            cancellationToken);

        _almacenToken.GuardarToken(respuesta.Token);

        return respuesta;
    }

    // LISTAR VIDEOJUEGOS
    public Task<PaginaDto<VideojuegoDto>> ListarAsync(
        int pagina,
        int tamano,
        string? texto,
        CancellationToken cancellationToken = default)
    {
        string ruta = $"{Rutas.Videojuegos}?pagina={pagina}&tamano={tamano}";

        if (!string.IsNullOrWhiteSpace(texto))
        {
            ruta += $"&texto={Uri.EscapeDataString(texto)}";
        }

        return EnviarYLeerAsync<PaginaDto<VideojuegoDto>>(
            HttpMethod.Get,
            ruta,
            null,
            cancellationToken);
    }

    // OBTENER UN VIDEOJUEGO
    public Task<VideojuegoDto> ObtenerAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        string ruta = string.Format(Rutas.ObtenerVideojuego, id);

        return EnviarYLeerAsync<VideojuegoDto>(
            HttpMethod.Get,
            ruta,
            null,
            cancellationToken);
    }

    // CREAR VIDEOJUEGO
    public Task<VideojuegoDto> CrearAsync(
        VideojuegoDto videojuego,
        CancellationToken cancellationToken = default)
    {
        return EnviarYLeerAsync<VideojuegoDto>(
            HttpMethod.Post,
            Rutas.Videojuegos,
            videojuego,
            cancellationToken);
    }

    // ACTUALIZAR VIDEOJUEGO
    public async Task ActualizarAsync(
        int id,
        VideojuegoDto videojuego,
        CancellationToken cancellationToken = default)
    {
        string ruta = string.Format(Rutas.ObtenerVideojuego, id);

        using var respuesta = await _httpClient.PutAsJsonAsync(
            ruta,
            videojuego,
            cancellationToken);

        await ComprobarRespuestaAsync(respuesta, cancellationToken);
    }

    // ELIMINAR VIDEOJUEGO
    public async Task EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        string ruta = string.Format(Rutas.ObtenerVideojuego, id);

        using var respuesta = await _httpClient.DeleteAsync(
            ruta,
            cancellationToken);

        await ComprobarRespuestaAsync(respuesta, cancellationToken);
    }

    // IMPORTAR DATOS
    public Task<ImportacionResultado> ImportarAsync(
        DestinoImportacion destino,
        CancellationToken cancellationToken = default)
    {
        string ruta = $"{Rutas.Importar}?destino={destino}";

        return EnviarYLeerAsync<ImportacionResultado>(
            HttpMethod.Post,
            ruta,
            null,
            cancellationToken);
    }

    // MIGRAR DATOS
    public Task<ImportacionResultado> MigrarAsync(
        CancellationToken cancellationToken = default)
    {
        return EnviarYLeerAsync<ImportacionResultado>(
            HttpMethod.Post,
            Rutas.Migrar,
            null,
            cancellationToken);
    }

    // OBTENER CONFIGURACIÓN
    public Task<ConfiguracionDto> ObtenerConfiguracionAsync(
        CancellationToken cancellationToken = default)
    {
        return EnviarYLeerAsync<ConfiguracionDto>(
            HttpMethod.Get,
            Rutas.Configuracion,
            null,
            cancellationToken);
    }

    // CONSULTAR CHAT
    public Task<ConsultaResponse> ConsultarAsync(
        string pregunta,
        CancellationToken cancellationToken = default)
    {
        var solicitud = new ConsultaRequest(pregunta);

        return EnviarYLeerAsync<ConsultaResponse>(
            HttpMethod.Post,
            Rutas.Consultar,
            solicitud,
            cancellationToken);
    }

    /// <summary>
    /// Envía una petición HTTP y convierte su respuesta a un DTO.
    /// </summary>
    private async Task<T> EnviarYLeerAsync<T>(
        HttpMethod metodo,
        string ruta,
        object? contenido,
        CancellationToken cancellationToken)
    {
        using var solicitud = new HttpRequestMessage(metodo, ruta);

        if (contenido is not null)
        {
            solicitud.Content = JsonContent.Create(contenido);
        }

        using var respuesta = await _httpClient.SendAsync(
            solicitud,
            cancellationToken);

        await ComprobarRespuestaAsync(respuesta, cancellationToken);

        var resultado = await respuesta.Content.ReadFromJsonAsync<T>(
            cancellationToken: cancellationToken);

        if (resultado is null)
        {
            throw new ApiException(
                respuesta.StatusCode,
                "La API ha devuelto una respuesta vacía.");
        }

        return resultado;
    }

    /// <summary>
    /// Comprueba si la respuesta HTTP contiene algún error.
    /// </summary>
    private static async Task ComprobarRespuestaAsync(
        HttpResponseMessage respuesta,
        CancellationToken cancellationToken)
    {
        if (respuesta.IsSuccessStatusCode)
        {
            return;
        }

        string contenido = await respuesta.Content.ReadAsStringAsync(
            cancellationToken);

        throw new ApiException(
            respuesta.StatusCode,
            CrearMensajeError(respuesta.StatusCode, contenido));
    }

    private static readonly HashSet<string> TitulosGenericos =
    [
        "Unauthorized", "Forbidden", "Not Found", "Bad Request",
        "Internal Server Error", "An error occurred while processing your request."
    ];

    /// <summary>
    /// Convierte la respuesta de error de la API (ProblemDetails en JSON) en un texto
    /// legible para mostrarlo en las pantallas.
    /// </summary>
    private static string CrearMensajeError(HttpStatusCode estado, string contenido)
    {
        try
        {
            using var json = JsonDocument.Parse(contenido);
            var raiz = json.RootElement;

            // Errores de validación: se muestran todos los mensajes.
            if (raiz.TryGetProperty("errors", out var errores) &&
                errores.ValueKind == JsonValueKind.Object)
            {
                var mensajes = errores.EnumerateObject()
                    .SelectMany(e => e.Value.EnumerateArray())
                    .Select(m => m.GetString())
                    .Where(m => !string.IsNullOrWhiteSpace(m));

                return string.Join(" ", mensajes);
            }

            // Un título propio de la API ("Usuario o contraseña incorrectos"...); los
            // genéricos en inglés ("Unauthorized", "Not Found"...) se traducen abajo.
            if (raiz.TryGetProperty("title", out var titulo) &&
                titulo.GetString() is { Length: > 0 } texto &&
                !TitulosGenericos.Contains(texto))
            {
                return texto;
            }
        }
        catch (JsonException)
        {
            // La respuesta no era JSON: se usa el mensaje genérico del código de estado.
        }

        return estado switch
        {
            HttpStatusCode.Unauthorized => "No has iniciado sesión o la sesión ha caducado.",
            HttpStatusCode.Forbidden => "No tienes permiso para esta operación (solo administradores).",
            HttpStatusCode.NotFound => "No se ha encontrado el registro.",
            HttpStatusCode.InternalServerError => "Error interno en la API. Revisa la ventana de la API.",
            _ => $"Error en la comunicación con la API ({(int)estado})."
        };
    }
}
