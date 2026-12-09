using Microsoft.EntityFrameworkCore;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Infrastructure.Datos;

public class EfVideojuegoRepositorio : IVideojuegoRepositorio
{
    private readonly AppDbContext _db;

    public EfVideojuegoRepositorio(AppDbContext db) => _db = db;

    public async Task<PaginaResultado<Videojuego>> ListarAsync(int pagina, int tamano, string? texto, CancellationToken ct = default)
    {
        pagina = Math.Max(1, pagina);
        tamano = Math.Clamp(tamano, 1, 200);

        var query = _db.Videojuegos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            var filtro = texto.Trim();
            query = query.Where(v =>
                v.Nombre.Contains(filtro) ||
                (v.Genero != null && v.Genero.Contains(filtro)) ||
                (v.Editora != null && v.Editora.Contains(filtro)));
        }

        var total = await query.CountAsync(ct);
        var elementos = await query
            .OrderBy(v => v.Id)
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .ToListAsync(ct);

        return new PaginaResultado<Videojuego>(elementos, pagina, tamano, total);
    }

    public async Task<Videojuego?> ObtenerAsync(int id, CancellationToken ct = default)
        => await _db.Videojuegos.AsNoTracking().FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task<Videojuego> CrearAsync(Videojuego videojuego, CancellationToken ct = default)
    {
        _db.Videojuegos.Add(videojuego);
        await _db.SaveChangesAsync(ct);
        return videojuego;
    }

    public async Task<bool> ActualizarAsync(Videojuego videojuego, CancellationToken ct = default)
    {
        var existente = await _db.Videojuegos.FindAsync([videojuego.Id], ct);
        if (existente is null) return false;

        existente.Nombre = videojuego.Nombre;
        existente.Anio = videojuego.Anio;
        existente.Genero = videojuego.Genero;
        existente.Editora = videojuego.Editora;
        existente.VentasNA = videojuego.VentasNA;
        existente.VentasEU = videojuego.VentasEU;
        existente.VentasJP = videojuego.VentasJP;
        existente.VentasOtras = videojuego.VentasOtras;
        existente.VentasGlobales = videojuego.VentasGlobales;

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> EliminarAsync(int id, CancellationToken ct = default)
    {
        var existente = await _db.Videojuegos.FindAsync([id], ct);
        if (existente is null) return false;

        _db.Videojuegos.Remove(existente);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<int> InsertarLoteAsync(IEnumerable<Videojuego> lote, CancellationToken ct = default)
    {
        var lista = lote.ToList();
        if (lista.Count == 0) return 0;

        await _db.Videojuegos.AddRangeAsync(lista, ct);
        await _db.SaveChangesAsync(ct);
        return lista.Count;
    }

    public IQueryable<Videojuego> Consultar() => _db.Videojuegos.AsNoTracking();
}