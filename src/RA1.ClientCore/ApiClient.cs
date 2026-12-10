
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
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

        string mensaje = await respuesta.Content.ReadAsStringAsync(
            cancellationToken);

        if (string.IsNullOrWhiteSpace(mensaje))
        {
            mensaje = respuesta.ReasonPhrase ?? "Error en la comunicación con la API.";
        }

        throw new ApiException(respuesta.StatusCode, mensaje);
    }
}
