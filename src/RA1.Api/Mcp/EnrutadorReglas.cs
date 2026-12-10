using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using RA1.Contracts;

namespace RA1.Api.Mcp;

/// <summary>
/// Enrutador basado en reglas: compara la pregunta con las expresiones regulares de reglas.json
/// y, si alguna casa, llama a la herramienta MCP que indica. No usa IA. Las reglas se amplían
/// editando el JSON y reiniciando la API, sin recompilar.
/// </summary>
public sealed partial class EnrutadorReglas : IEnrutadorConsultas
{
    public const string Ruta = "Reglas";

    private static readonly char[] SignosExtremos = [' ', '\t', '\r', '\n', '¿', '?', '¡', '!', '.', ',', ';', ':'];

    private readonly ClienteMcp _cliente;
    private readonly ILogger<EnrutadorReglas> _logger;
    private readonly IReadOnlyDictionary<string, Dictionary<string, string>> _traducciones;
    private readonly List<(Regla Regla, Regex[] Patrones)> _reglas;

    public EnrutadorReglas(ClienteMcp cliente, IHostEnvironment entorno, ILogger<EnrutadorReglas> logger)
    {
        _cliente = cliente;
        _logger = logger;

        var ruta = Path.Combine(entorno.ContentRootPath, "reglas.json");
        var fichero = JsonSerializer.Deserialize<FicheroReglas>(File.ReadAllText(ruta), JsonSerializerOptions.Web)
            ?? throw new InvalidOperationException("reglas.json está vacío.");

        _traducciones = fichero.Traducciones;
        _reglas = fichero.Reglas
            .Select(r => (r, r.Patrones.Select(p =>
                new Regex(p, RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250))).ToArray()))
            .ToList();
    }

    public async Task<ConsultaResponse?> ResolverAsync(string pregunta, CancellationToken ct = default)
    {
        var original = Espacios().Replace(pregunta.Normalize(NormalizationForm.FormC), " ").Trim(SignosExtremos);
        var normalizada = Normalizar(original);

        foreach (var (regla, patrones) in _reglas)
        {
            foreach (var patron in patrones)
            {
                var coincidencia = patron.Match(normalizada);
                if (!coincidencia.Success || !TryArgumentos(regla, coincidencia, original, out var argumentos))
                    continue;

                var respuesta = await _cliente.LlamarHerramientaAsync(regla.Herramienta, argumentos, ct);

                // La herramienta no encuentra nada: quizá la pregunta no era de esta regla.
                if (regla.DescartarSiEmpieza is { } inicio && respuesta.StartsWith(inicio, StringComparison.Ordinal))
                    break;

                _logger.LogInformation("Pregunta resuelta con la regla «{Regla}».", regla.Nombre);
                return new ConsultaResponse(respuesta, Ruta);
            }
        }

        return null;
    }

    /// <summary>Minúsculas y sin tildes, letra a letra, para que las posiciones coincidan con el original.</summary>
    private static string Normalizar(string texto) =>
        string.Concat(texto.Select(c => char.ToLowerInvariant(c.ToString().Normalize(NormalizationForm.FormD)[0])));

    /// <summary>
    /// Rellena los argumentos de la herramienta. En reglas.json un valor puede ser fijo (1),
    /// un grupo de la expresión ("{texto}"), un número ("{n:int}") o un grupo traducido con una
    /// de las tablas ("{genero:generos}"). Si falta una traducción, la regla no se aplica.
    /// </summary>
    private bool TryArgumentos(
        Regla regla, Match coincidencia, string original, out Dictionary<string, object?> argumentos)
    {
        argumentos = [];
        foreach (var (nombre, valor) in regla.Argumentos)
        {
            var marcador = valor.ValueKind == JsonValueKind.String ? Marcador().Match(valor.GetString()!) : Match.Empty;
            if (!marcador.Success)
            {
                argumentos[nombre] = valor;
                continue;
            }

            var grupo = coincidencia.Groups[marcador.Groups["grupo"].Value];
            if (!grupo.Success) return false;

            var tipo = marcador.Groups["tipo"].Value;
            if (tipo == "")
            {
                // Se usa el texto tal como lo escribió el usuario, con sus tildes.
                argumentos[nombre] = original.Substring(grupo.Index, grupo.Length).Trim();
            }
            else if (tipo == "int")
            {
                if (!int.TryParse(grupo.Value, CultureInfo.InvariantCulture, out var numero)) return false;
                argumentos[nombre] = numero;
            }
            else
            {
                if (!_traducciones[tipo].TryGetValue(grupo.Value.Trim(), out var traducido)) return false;
                argumentos[nombre] = traducido;
            }
        }

        return true;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Espacios();

    [GeneratedRegex(@"^\{(?<grupo>\w+)(?::(?<tipo>\w+))?\}$")]
    private static partial Regex Marcador();

    private sealed record FicheroReglas(
        Dictionary<string, Dictionary<string, string>> Traducciones, List<Regla> Reglas);

    private sealed record Regla(
        string Nombre, List<string> Patrones, string Herramienta,
        Dictionary<string, JsonElement> Argumentos, string? DescartarSiEmpieza = null);
}
