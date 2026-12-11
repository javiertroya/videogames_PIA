using System.Data;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Infrastructure.Memoria;

public class DataSetVideojuegoRepositorio : IVideojuegoRepositorio
{
    private const string Tabla = "Videojuegos";
    private readonly AlmacenDataSet _almacen;

    public DataSetVideojuegoRepositorio(AlmacenDataSet almacen) => _almacen = almacen;

    private static Videojuego Mapear(DataRow r) => new()
    {
        Id = r.Field<int>("Id"),
        Nombre = r.Field<string>("Nombre") ?? string.Empty,
        Anio = r.IsNull("Anio") ? null : r.Field<int>("Anio"),
        Genero = r.IsNull("Genero") ? null : r.Field<string>("Genero"),
        Editora = r.IsNull("Editora") ? null : r.Field<string>("Editora"),
        VentasNA = r.Field<decimal>("VentasNA"),
        VentasEU = r.Field<decimal>("VentasEU"),
        VentasJP = r.Field<decimal>("VentasJP"),
        VentasOtras = r.Field<decimal>("VentasOtras"),
        VentasGlobales = r.Field<decimal>("VentasGlobales")
    };

    private static DataRow? Buscar(DataSet ds, int id) =>
        ds.Tables[Tabla]!.AsEnumerable().FirstOrDefault(r => r.Field<int>("Id") == id);

    public Task<PaginaResultado<Videojuego>> ListarAsync(int pagina, int tamano, string? texto, CancellationToken ct = default)
    {
        pagina = Math.Max(1, pagina);
        tamano = Math.Clamp(tamano, 1, 200);

        // LINQ to DataSet: se filtra y se pagina con el cerrojo tomado.
        var resultado = _almacen.Leer(ds =>
        {
            IEnumerable<Videojuego> query = ds.Tables[Tabla]!.AsEnumerable().Select(Mapear);

            if (!string.IsNullOrWhiteSpace(texto))
            {
                var filtro = texto.Trim();
                query = query.Where(v =>
                    v.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    (v.Genero != null && v.Genero.Contains(filtro, StringComparison.OrdinalIgnoreCase)) ||
                    (v.Editora != null && v.Editora.Contains(filtro, StringComparison.OrdinalIgnoreCase)));
            }

            var filtrados = query.OrderBy(v => v.Id).ToList();
            var elementos = filtrados.Skip((pagina - 1) * tamano).Take(tamano).ToList();
            return new PaginaResultado<Videojuego>(elementos, pagina, tamano, filtrados.Count);
        });

        return Task.FromResult(resultado);
    }

    public Task<Videojuego?> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var videojuego = _almacen.Leer(ds => Buscar(ds, id) is { } fila ? Mapear(fila) : null);
        return Task.FromResult(videojuego);
    }

    public Task<Videojuego> CrearAsync(Videojuego videojuego, CancellationToken ct = default) =>
        _almacen.ModificarAsync(ds =>
        {
            var tabla = ds.Tables[Tabla]!;
            var fila = tabla.NewRow();
            RellenarFila(fila, videojuego);
            tabla.Rows.Add(fila);
            videojuego.Id = fila.Field<int>("Id");
            return videojuego;
        }, ct);

    public Task<bool> ActualizarAsync(Videojuego videojuego, CancellationToken ct = default) =>
        _almacen.ModificarAsync(ds =>
        {
            var fila = Buscar(ds, videojuego.Id);
            if (fila is null) return false;

            RellenarFila(fila, videojuego);
            return true;
        }, ct);

    public Task<bool> EliminarAsync(int id, CancellationToken ct = default) =>
        _almacen.ModificarAsync(ds =>
        {
            var fila = Buscar(ds, id);
            if (fila is null) return false;

            ds.Tables[Tabla]!.Rows.Remove(fila);
            return true;
        }, ct);

    public async Task<int> InsertarLoteAsync(IEnumerable<Videojuego> lote, CancellationToken ct = default)
    {
        var lista = lote.ToList();
        if (lista.Count == 0) return 0;

        return await _almacen.ModificarAsync(ds =>
        {
            var tabla = ds.Tables[Tabla]!;
            foreach (var v in lista)
            {
                var fila = tabla.NewRow();
                RellenarFila(fila, v);
                tabla.Rows.Add(fila);
            }
            return lista.Count;
        }, ct);
    }

    /// <summary>
    /// Base LINQ para las herramientas MCP. Se devuelve una copia de las filas tomada con el
    /// cerrojo, para que la consulta no lea el DataSet mientras otro lo modifica.
    /// </summary>
    public IQueryable<Videojuego> Consultar() =>
        _almacen.Leer(ds => ds.Tables[Tabla]!.AsEnumerable().Select(Mapear).ToList()).AsQueryable();

    private static void RellenarFila(DataRow fila, Videojuego v)
    {
        fila["Nombre"] = v.Nombre;
        fila["Anio"] = v.Anio.HasValue ? v.Anio.Value : DBNull.Value;
        fila["Genero"] = v.Genero is not null ? v.Genero : DBNull.Value;
        fila["Editora"] = v.Editora is not null ? v.Editora : DBNull.Value;
        fila["VentasNA"] = v.VentasNA;
        fila["VentasEU"] = v.VentasEU;
        fila["VentasJP"] = v.VentasJP;
        fila["VentasOtras"] = v.VentasOtras;
        fila["VentasGlobales"] = v.VentasGlobales;
    }
}
