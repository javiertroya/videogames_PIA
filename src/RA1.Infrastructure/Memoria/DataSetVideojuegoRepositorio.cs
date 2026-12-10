using System.Data;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Infrastructure.Memoria;

public class DataSetVideojuegoRepositorio : IVideojuegoRepositorio
{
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

    public Task<PaginaResultado<Videojuego>> ListarAsync(int pagina, int tamano, string? texto, CancellationToken ct = default)
    {
        pagina = Math.Max(1, pagina);
        tamano = Math.Clamp(tamano, 1, 200);

        IEnumerable<Videojuego> query = _almacen.TablaVideojuegos.AsEnumerable().Select(Mapear);

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var filtro = texto.Trim();
            query = query.Where(v =>
                v.Nombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                (v.Genero != null && v.Genero.Contains(filtro, StringComparison.OrdinalIgnoreCase)) ||
                (v.Editora != null && v.Editora.Contains(filtro, StringComparison.OrdinalIgnoreCase)));
        }

        var filtrados = query.OrderBy(v => v.Id).ToList();
        var total = filtrados.Count;
        var elementos = filtrados.Skip((pagina - 1) * tamano).Take(tamano).ToList();

        return Task.FromResult(new PaginaResultado<Videojuego>(elementos, pagina, tamano, total));
    }

    public Task<Videojuego?> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var fila = _almacen.TablaVideojuegos.AsEnumerable()
            .FirstOrDefault(r => r.Field<int>("Id") == id);
        return Task.FromResult(fila is null ? null : Mapear(fila));
    }

    public async Task<Videojuego> CrearAsync(Videojuego videojuego, CancellationToken ct = default)
    {
        var fila = _almacen.TablaVideojuegos.NewRow();
        RellenarFila(fila, videojuego);
        _almacen.TablaVideojuegos.Rows.Add(fila);
        videojuego.Id = fila.Field<int>("Id");

        await _almacen.GuardarAsync(ct);
        return videojuego;
    }

    public async Task<bool> ActualizarAsync(Videojuego videojuego, CancellationToken ct = default)
    {
        var fila = _almacen.TablaVideojuegos.AsEnumerable()
            .FirstOrDefault(r => r.Field<int>("Id") == videojuego.Id);
        if (fila is null) return false;

        RellenarFila(fila, videojuego);
        await _almacen.GuardarAsync(ct);
        return true;
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken ct = default)
    {
        var fila = _almacen.TablaVideojuegos.AsEnumerable()
            .FirstOrDefault(r => r.Field<int>("Id") == id);
        if (fila is null) return false;

        _almacen.TablaVideojuegos.Rows.Remove(fila);
        await _almacen.GuardarAsync(ct);
        return true;
    }

    public async Task<int> InsertarLoteAsync(IEnumerable<Videojuego> lote, CancellationToken ct = default)
    {
        int contador = 0;
        foreach (var v in lote)
        {
            var fila = _almacen.TablaVideojuegos.NewRow();
            RellenarFila(fila, v);
            _almacen.TablaVideojuegos.Rows.Add(fila);
            contador++;
        }

        if (contador > 0)
            await _almacen.GuardarAsync(ct);

        return contador;
    }

    public IQueryable<Videojuego> Consultar()
        => _almacen.TablaVideojuegos.AsEnumerable().Select(Mapear).AsQueryable();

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