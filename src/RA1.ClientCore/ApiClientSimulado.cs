
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using RA1.Contracts;

namespace RA1.ClientCore;

/// <summary>
/// Cliente simulado que trabaja con videojuegos en memoria.
/// </summary>
public class ApiClientSimulado : IApiClient
{
    private readonly List<VideojuegoDto> _videojuegos = new();
    private const int Retardo = 300;
    private int _siguienteId = 31;

    public ApiClientSimulado()
    {
        string[] nombres =
        {
            "Grand Theft Auto V", "Minecraft", "The Last of Us",
            "God of War", "Uncharted 4", "Horizon Zero Dawn",
            "Bloodborne", "Persona 5", "Final Fantasy XV",
            "Red Dead Redemption 2", "FIFA 18", "Call of Duty",
            "The Witcher 3", "Overwatch", "Dark Souls III",
            "Spider-Man", "Ghost of Tsushima", "Elden Ring",
            "Cyberpunk 2077", "Resident Evil 2", "Gran Turismo Sport",
            "Detroit Become Human", "Days Gone", "Death Stranding",
            "Ratchet & Clank", "Until Dawn", "Nioh",
            "Monster Hunter World", "Sekiro", "Final Fantasy VII Remake"
        };

        string[] generos =
        {
            "Acción", "Aventura", "RPG", "Deportes", "Shooter"
        };

        for (int i = 0; i < nombres.Length; i++)
        {
            _videojuegos.Add(new VideojuegoDto(
                i + 1,
                nombres[i],
                2014 + (i % 10),
                generos[i % generos.Length],
                "Sony",
                1.5m + i,
                2.0m + i,
                0.5m + i,
                1.0m + i,
                5.0m + i
            ));
        }
    }

    private static Task EsperarAsync(CancellationToken cancellationToken)
    {
        return Task.Delay(Retardo, cancellationToken);
    }

    public async Task<TokenResponse> LoginAsync(
        LoginRequest solicitud,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return new TokenResponse(
            "token-simulado",
            DateTime.UtcNow.AddHours(2),
            solicitud.NombreUsuario,
            "Admin");
    }

    public async Task<TokenResponse> RegistroAsync(
        RegistroRequest solicitud,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return new TokenResponse(
            "token-simulado",
            DateTime.UtcNow.AddHours(2),
            solicitud.NombreUsuario,
            "Usuario");
    }

    public async Task<PaginaDto<VideojuegoDto>> ListarAsync(
        int pagina,
        int tamano,
        string? texto,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        IEnumerable<VideojuegoDto> consulta = _videojuegos;

        if (!string.IsNullOrWhiteSpace(texto))
        {
            consulta = consulta.Where(v =>
                v.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase));
        }

        int total = consulta.Count();

        var elementos = consulta
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .ToList();

        int totalPaginas = (int)Math.Ceiling((double)total / tamano);

        return new PaginaDto<VideojuegoDto>(
            elementos,
            pagina,
            tamano,
            total,
            totalPaginas);
    }

    public async Task<VideojuegoDto> ObtenerAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return _videojuegos.FirstOrDefault(v => v.Id == id)
            ?? throw new ApiException(
                System.Net.HttpStatusCode.NotFound,
                "No se ha encontrado el videojuego.");
    }

    public async Task<VideojuegoDto> CrearAsync(
        VideojuegoDto videojuego,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        var nuevo = videojuego with { Id = _siguienteId++ };

        _videojuegos.Add(nuevo);

        return nuevo;
    }

    public async Task ActualizarAsync(
        int id,
        VideojuegoDto videojuego,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        int indice = _videojuegos.FindIndex(v => v.Id == id);

        if (indice == -1)
        {
            throw new ApiException(
                System.Net.HttpStatusCode.NotFound,
                "No se ha encontrado el videojuego.");
        }

        _videojuegos[indice] = videojuego with { Id = id };
    }

    public async Task EliminarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        var videojuego = _videojuegos.FirstOrDefault(v => v.Id == id);

        if (videojuego is null)
        {
            throw new ApiException(
                System.Net.HttpStatusCode.NotFound,
                "No se ha encontrado el videojuego.");
        }

        _videojuegos.Remove(videojuego);
    }

    public async Task<ImportacionResultado> ImportarAsync(
        DestinoImportacion destino,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return new ImportacionResultado(destino, 30, 0, TimeSpan.FromMilliseconds(Retardo));
    }

    public async Task<ImportacionResultado> MigrarAsync(
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return new ImportacionResultado(
            DestinoImportacion.MySql,
            _videojuegos.Count,
            0,
            TimeSpan.FromMilliseconds(Retardo));
    }

    public async Task<ConfiguracionDto> ObtenerConfiguracionAsync(
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return new ConfiguracionDto("Memoria", "Simulado");
    }

    public async Task<ConsultaResponse> ConsultarAsync(
        string pregunta,
        CancellationToken cancellationToken = default)
    {
        await EsperarAsync(cancellationToken);

        return new ConsultaResponse(
            $"Respuesta simulada a: {pregunta}",
            "Simulado");
    }
}
