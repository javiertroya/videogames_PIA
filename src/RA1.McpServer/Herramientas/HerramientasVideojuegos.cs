using System.ComponentModel;
using System.Globalization;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using ModelContextProtocol.Server;
using RA1.Domain.Entidades;

namespace RA1.McpServer.Herramientas;

/// <summary>Las cinco herramientas MCP. Todas consultan con LINQ y responden con texto en español.</summary>
[McpServerToolType]
public class HerramientasVideojuegos(ConsultaVideojuegos datos)
{
    private const int MaximoResultados = 20;
    private const string Generos =
        "Action, Action-Adventure, Adventure, Fighting, Misc, MMO, Music, Party, Platform, Puzzle, " +
        "Racing, Role-Playing, Shooter, Simulation, Sports, Strategy, Visual Novel";

    private static readonly CultureInfo Espanol = CultureInfo.GetCultureInfo("es-ES");

    [McpServerTool(Name = "contar_juegos", ReadOnly = true)]
    [Description("Cuenta cuántos juegos de PS4 hay, con filtros opcionales por género, editora y año.")]
    public async Task<string> ContarJuegos(
        [Description("Género en inglés. Valores: " + Generos)] string? genero = null,
        [Description("Editora o parte de su nombre, por ejemplo Ubisoft")] string? editora = null,
        [Description("Año de lanzamiento, por ejemplo 2016")] int? anio = null,
        CancellationToken ct = default)
    {
        var consulta = Filtrar(await datos.ObtenerAsync(ct), genero, editora, anio);
        var total = await consulta.ContarAsync(ct);

        return total == 1
            ? $"Hay 1 juego{DescribirFiltros(genero, editora, anio)}."
            : $"Hay {total} juegos{DescribirFiltros(genero, editora, anio)}.";
    }

    [McpServerTool(Name = "top_juegos", ReadOnly = true)]
    [Description("Lista los juegos de PS4 más vendidos, en todo el mundo o en una región. " +
        "Con n=1 y un género da el juego estrella (el más vendido) de ese género.")]
    public async Task<string> TopJuegos(
        [Description("Cuántos juegos mostrar, de 1 a 20")] int n = 5,
        [Description("Región de las ventas. Valores: Global, NA (Norteamérica), EU (Europa), JP (Japón), Otras")] string region = "Global",
        [Description("Género en inglés. Valores: " + Generos)] string? genero = null,
        [Description("Año de lanzamiento, por ejemplo 2016")] int? anio = null,
        CancellationToken ct = default)
    {
        Expression<Func<Videojuego, decimal>>? ventas = region.Trim().ToUpperInvariant() switch
        {
            "GLOBAL" => v => v.VentasGlobales,
            "NA" => v => v.VentasNA,
            "EU" => v => v.VentasEU,
            "JP" => v => v.VentasJP,
            "OTRAS" => v => v.VentasOtras,
            _ => null
        };
        if (ventas is null)
            return "Región no válida. Usa Global, NA, EU, JP u Otras.";

        var juegos = await Filtrar(await datos.ObtenerAsync(ct), genero, null, anio)
            .OrderByDescending(ventas)
            .ThenBy(v => v.Nombre)
            .Take(Math.Clamp(n, 1, MaximoResultados))
            .AListaAsync(ct);

        if (juegos.Count == 0)
            return $"No hay juegos{DescribirFiltros(genero, null, anio)}.";

        var valor = ventas.Compile();
        var lineas = juegos.Select((v, i) => $"{i + 1}. {v.Nombre}: {Millones(valor(v))}");
        return $"Juegos más vendidos ({NombreRegion(region)}){DescribirFiltros(genero, null, anio)}:\n{string.Join('\n', lineas)}";
    }

    [McpServerTool(Name = "estadisticas_por", ReadOnly = true)]
    [Description("Agrupa los juegos por género, editora o año y muestra las ventas globales o la cantidad de juegos de cada grupo.")]
    public async Task<string> EstadisticasPor(
        [Description("Por qué campo agrupar. Valores: Genero, Editora, Anio")] string agrupar_por,
        [Description("Qué calcular. Valores: Ventas (ventas globales), Cantidad (número de juegos)")] string medida = "Ventas",
        CancellationToken ct = default)
    {
        var porCantidad = medida.Trim().Equals("Cantidad", StringComparison.OrdinalIgnoreCase);
        if (!porCantidad && !medida.Trim().Equals("Ventas", StringComparison.OrdinalIgnoreCase))
            return "Medida no válida. Usa Ventas o Cantidad.";

        var consulta = await datos.ObtenerAsync(ct);
        List<Grupo>? grupos = agrupar_por.Trim().ToUpperInvariant() switch
        {
            "GENERO" or "GÉNERO" => await AgruparAsync(consulta, v => v.Genero, porCantidad, ct),
            "EDITORA" => await AgruparAsync(consulta, v => v.Editora, porCantidad, ct),
            "ANIO" or "AÑO" => await AgruparAsync(consulta, v => v.Anio, porCantidad, ct),
            _ => null
        };
        if (grupos is null)
            return "Agrupación no válida. Usa Genero, Editora o Anio.";
        if (grupos.Count == 0)
            return "No hay juegos guardados.";

        var lineas = grupos.Select((g, i) =>
            $"{i + 1}. {g.Clave}: {(porCantidad ? $"{g.Cantidad} juegos" : Millones(g.Ventas))}");
        var titulo = porCantidad ? "Cantidad de juegos" : "Ventas globales";
        return $"{titulo} por {NombreAgrupacion(agrupar_por)}:\n{string.Join('\n', lineas)}";
    }

    [McpServerTool(Name = "buscar_por_nombre", ReadOnly = true)]
    [Description("Busca juegos de PS4 cuyo nombre contenga un texto.")]
    public async Task<string> BuscarPorNombre(
        [Description("Texto a buscar en el nombre, por ejemplo FIFA")] string texto,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return "Indica el texto que quieres buscar.";

        var consulta = FiltrarPorNombre(await datos.ObtenerAsync(ct), texto);
        var total = await consulta.ContarAsync(ct);
        if (total == 0)
            return $"No hay juegos que contengan «{texto.Trim()}».";

        var juegos = await consulta.OrderBy(v => v.Nombre).Take(MaximoResultados).AListaAsync(ct);
        var lineas = juegos.Select(v => $"- {v.Nombre} ({v.Anio?.ToString() ?? "año desconocido"})");
        var aviso = total > juegos.Count ? $", se muestran {juegos.Count}" : "";
        return $"Juegos que contienen «{texto.Trim()}» ({total}{aviso}):\n{string.Join('\n', lineas)}";
    }

    [McpServerTool(Name = "detalle_juego", ReadOnly = true)]
    [Description("Muestra la ficha de un juego de PS4: año, género, editora y ventas en cada región.")]
    public async Task<string> DetalleJuego(
        [Description("Nombre del juego, por ejemplo God of War")] string nombre,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            return "Indica el nombre del juego.";

        var buscado = nombre.Trim();
        var candidatos = await FiltrarPorNombre(await datos.ObtenerAsync(ct), buscado).AListaAsync(ct);

        // Primero el nombre exacto (sin contar el «(PS4)» final), luego el que empiece igual y por último el más corto.
        var juego = candidatos
            .OrderByDescending(v => SinParentesisFinal(v.Nombre).Equals(SinParentesisFinal(buscado), StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(v => v.Nombre.StartsWith(buscado, StringComparison.OrdinalIgnoreCase))
            .ThenBy(v => v.Nombre.Length)
            .FirstOrDefault();

        if (juego is null)
            return $"No encuentro ningún juego llamado «{buscado}».";

        return $"""
            {juego.Nombre}
            Año: {juego.Anio?.ToString() ?? "desconocido"}
            Género: {juego.Genero ?? "desconocido"}
            Editora: {juego.Editora ?? "desconocida"}
            Ventas en Norteamérica: {Millones(juego.VentasNA)}
            Ventas en Europa: {Millones(juego.VentasEU)}
            Ventas en Japón: {Millones(juego.VentasJP)}
            Ventas en el resto del mundo: {Millones(juego.VentasOtras)}
            Ventas globales: {Millones(juego.VentasGlobales)}
            """;
    }

    private sealed record Grupo(string Clave, int Cantidad, decimal Ventas);

    private static async Task<List<Grupo>> AgruparAsync<TClave>(
        IQueryable<Videojuego> consulta, Expression<Func<Videojuego, TClave>> clave, bool porCantidad, CancellationToken ct)
    {
        var grupos = consulta
            .GroupBy(clave)
            .Select(g => new { g.Key, Cantidad = g.Count(), Ventas = g.Sum(v => v.VentasGlobales) });

        grupos = porCantidad
            ? grupos.OrderByDescending(g => g.Cantidad)
            : grupos.OrderByDescending(g => g.Ventas);

        var lista = await grupos.Take(MaximoResultados).AListaAsync(ct);
        return lista.Select(g => new Grupo(g.Key?.ToString() ?? "Sin dato", g.Cantidad, g.Ventas)).ToList();
    }

    // Se compara en minúsculas para que funcione igual en MySQL y en el DataSet.
    private static IQueryable<Videojuego> Filtrar(IQueryable<Videojuego> consulta, string? genero, string? editora, int? anio)
    {
        if (!string.IsNullOrWhiteSpace(genero))
        {
            var g = genero.Trim().ToLower();
            consulta = consulta.Where(v => v.Genero != null && v.Genero.ToLower() == g);
        }
        if (!string.IsNullOrWhiteSpace(editora))
        {
            var e = editora.Trim().ToLower();
            consulta = consulta.Where(v => v.Editora != null && v.Editora.ToLower().Contains(e));
        }
        if (anio is not null)
            consulta = consulta.Where(v => v.Anio == anio);

        return consulta;
    }

    private static IQueryable<Videojuego> FiltrarPorNombre(IQueryable<Videojuego> consulta, string texto)
    {
        var t = texto.Trim().ToLower();
        return consulta.Where(v => v.Nombre.ToLower().Contains(t));
    }

    private static string DescribirFiltros(string? genero, string? editora, int? anio)
    {
        var partes = new List<string>();
        if (!string.IsNullOrWhiteSpace(genero)) partes.Add($" del género {genero.Trim()}");
        if (!string.IsNullOrWhiteSpace(editora)) partes.Add($" de la editora {editora.Trim()}");
        if (anio is not null) partes.Add($" del año {anio}");
        return string.Concat(partes);
    }

    private static string NombreRegion(string region) => region.Trim().ToUpperInvariant() switch
    {
        "NA" => "Norteamérica",
        "EU" => "Europa",
        "JP" => "Japón",
        "OTRAS" => "resto del mundo",
        _ => "todo el mundo"
    };

    private static string NombreAgrupacion(string campo) => campo.Trim().ToUpperInvariant() switch
    {
        "EDITORA" => "editora",
        "ANIO" or "AÑO" => "año",
        _ => "género"
    };

    private static string SinParentesisFinal(string nombre) => Regex.Replace(nombre, @"\s*\([^)]*\)$", "");

    private static string Millones(decimal valor) => $"{valor.ToString("0.##", Espanol)} millones";
}
