using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Options;
using RA1.Domain.Entidades;
using RA1.Infrastructure.Opciones;
using System.Formats.Asn1;
using System.Globalization;
using System.Text;

namespace RA1.Infrastructure.Importacion;

public class LectorCsvVideojuegos
{
    private readonly ImportacionOptions _opciones;

    public LectorCsvVideojuegos(IOptions<ImportacionOptions> opciones)
    {
        _opciones = opciones.Value;
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public async Task<(List<Videojuego> Juegos, int Descartadas)> LeerAsync(CancellationToken ct = default)
    {
        var juegos = new List<Videojuego>();
        int descartadas = 0;

        var encoding = Encoding.GetEncoding(_opciones.CodigoPaginaCsv);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            NewLine = "\r",
            HasHeaderRecord = true,
            MissingFieldFound = null,
            BadDataFound = null
        };

        using var stream = new FileStream(_opciones.RutaCsv, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, useAsync: true);
        using var reader = new StreamReader(stream, encoding);
        using var csv = new CsvReader(reader, config);

        csv.Context.RegisterClassMap<VideojuegoCsvMap>();

        await foreach (var registro in csv.GetRecordsAsync<VideojuegoCsvFila>(ct))
        {
            var nombre = LimpiarTexto(registro.Game);
            if (string.IsNullOrWhiteSpace(nombre))
            {
                descartadas++;
                continue;
            }

            juegos.Add(new Videojuego
            {
                Nombre = nombre,
                Anio = ParsearAnio(registro.Year),
                Genero = LimpiarTexto(registro.Genre),
                Editora = LimpiarTexto(registro.Publisher),
                VentasNA = ParsearDecimal(registro.NorthAmerica),
                VentasEU = ParsearDecimal(registro.Europe),
                VentasJP = ParsearDecimal(registro.Japan),
                VentasOtras = ParsearDecimal(registro.RestOfWorld),
                VentasGlobales = ParsearDecimal(registro.Global)
            });
        }

        return (juegos, descartadas);
    }

    private static string? LimpiarTexto(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) return null;
        var limpio = valor.Replace('\u00A0', ' ').Trim();
        return string.IsNullOrWhiteSpace(limpio) ? null : limpio;
    }

    private static int? ParsearAnio(string? valor)
    {
        var limpio = LimpiarTexto(valor);
        if (limpio is null || limpio.Equals("N/A", StringComparison.OrdinalIgnoreCase))
            return null;
        return int.TryParse(limpio, out var anio) ? anio : null;
    }

    private static decimal ParsearDecimal(string? valor)
    {
        var limpio = LimpiarTexto(valor);
        return decimal.TryParse(limpio, NumberStyles.Any, CultureInfo.InvariantCulture, out var num) ? num : 0m;
    }

    private sealed class VideojuegoCsvFila
    {
        public string? Game { get; set; }
        public string? Year { get; set; }
        public string? Genre { get; set; }
        public string? Publisher { get; set; }
        public string? NorthAmerica { get; set; }
        public string? Europe { get; set; }
        public string? Japan { get; set; }
        public string? RestOfWorld { get; set; }
        public string? Global { get; set; }
    }

    private sealed class VideojuegoCsvMap : ClassMap<VideojuegoCsvFila>
    {
        public VideojuegoCsvMap()
        {
            Map(m => m.Game).Name("Game");
            Map(m => m.Year).Name("Year");
            Map(m => m.Genre).Name("Genre");
            Map(m => m.Publisher).Name("Publisher");
            Map(m => m.NorthAmerica).Name("North America");
            Map(m => m.Europe).Name("Europe");
            Map(m => m.Japan).Name("Japan");
            Map(m => m.RestOfWorld).Name("Rest of World");
            Map(m => m.Global).Name("Global");
        }
    }
}