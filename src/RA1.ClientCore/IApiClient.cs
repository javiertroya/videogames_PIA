
using RA1.Contracts;

namespace RA1.ClientCore;

/// <summary>
/// Define las operaciones disponibles para comunicarse con la API.
/// </summary>
public interface IApiClient
{
    Task<TokenResponse> LoginAsync(
        LoginRequest solicitud,
        CancellationToken cancellationToken = default);

    Task<TokenResponse> RegistroAsync(
        RegistroRequest solicitud,
        CancellationToken cancellationToken = default);

    Task<PaginaDto<VideojuegoDto>> ListarAsync(
        int pagina,
        int tamano,
        string? texto,
        CancellationToken cancellationToken = default);

    Task<VideojuegoDto> ObtenerAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<VideojuegoDto> CrearAsync(
        VideojuegoDto videojuego,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
    int id,
    VideojuegoDto videojuego,
    CancellationToken cancellationToken = default);

    Task EliminarAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ImportacionResultado> ImportarAsync(
        DestinoImportacion destino,
        CancellationToken cancellationToken = default);

    Task<ImportacionResultado> MigrarAsync(
        CancellationToken cancellationToken = default);

    Task<ConfiguracionDto> ObtenerConfiguracionAsync(
        CancellationToken cancellationToken = default);

    Task<ConsultaResponse> ConsultarAsync(
        string pregunta,
        CancellationToken cancellationToken = default);
}
