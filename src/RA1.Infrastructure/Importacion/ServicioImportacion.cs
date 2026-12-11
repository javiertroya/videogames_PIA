using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RA1.Contracts;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;
using RA1.Infrastructure.Opciones;

namespace RA1.Infrastructure.Importacion;

public class ServicioImportacion
{
    private readonly LectorCsvVideojuegos _lector;
    private readonly IServiceProvider _sp;
    private readonly ImportacionOptions _opciones;

    public ServicioImportacion(
        LectorCsvVideojuegos lector,
        IServiceProvider sp,
        IOptions<ImportacionOptions> opciones)
    {
        _lector = lector;
        _sp = sp;
        _opciones = opciones.Value;
    }

    /// <summary>
    /// Importa el CSV al destino. Los juegos que ya existen allí (mismo nombre y año) se
    /// descartan, así que repetir la importación no duplica datos.
    /// </summary>
    public async Task<ImportacionResultado> ImportarAsync(DestinoImportacion destino, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var (juegos, descartadasCsv) = await _lector.LeerAsync(ct);

        var clave = destino == DestinoImportacion.Memoria ? "Memoria" : "MySql";
        var repo = _sp.GetRequiredKeyedService<IVideojuegoRepositorio>(clave);

        var (nuevos, repetidos) = await FiltrarExistentesAsync(repo, juegos, ct);
        var insertadas = await InsertarPorLotesAsync(repo, nuevos, ct);

        sw.Stop();
        return new ImportacionResultado(destino, insertadas, descartadasCsv + repetidos, sw.Elapsed);
    }

    /// <summary>Copia a MySQL los juegos de memoria que aún no están en MySQL.</summary>
    public async Task<ImportacionResultado> MigrarMemoriaAMySqlAsync(CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var repoMemoria = _sp.GetRequiredKeyedService<IVideojuegoRepositorio>("Memoria");
        var repoMySql = _sp.GetRequiredKeyedService<IVideojuegoRepositorio>("MySql");

        // Copias sin Id: MySQL asigna los suyos.
        var todosEnMemoria = repoMemoria.Consultar()
            .Select(v => new Videojuego
            {
                Nombre = v.Nombre,
                Anio = v.Anio,
                Genero = v.Genero,
                Editora = v.Editora,
                VentasNA = v.VentasNA,
                VentasEU = v.VentasEU,
                VentasJP = v.VentasJP,
                VentasOtras = v.VentasOtras,
                VentasGlobales = v.VentasGlobales
            })
            .ToList();

        var (nuevos, repetidos) = await FiltrarExistentesAsync(repoMySql, todosEnMemoria, ct);
        var insertadas = await InsertarPorLotesAsync(repoMySql, nuevos, ct);

        sw.Stop();
        return new ImportacionResultado(DestinoImportacion.MySql, insertadas, repetidos, sw.Elapsed);
    }

    private static async Task<(List<Videojuego> Nuevos, int Repetidos)> FiltrarExistentesAsync(
        IVideojuegoRepositorio repo, List<Videojuego> juegos, CancellationToken ct)
    {
        var consulta = repo.Consultar().Select(v => new { v.Nombre, v.Anio });

        // EF Core consulta MySQL de forma asíncrona; el DataSet ya está en memoria.
        var existentes = consulta.Provider is IAsyncQueryProvider
            ? await consulta.ToListAsync(ct)
            : consulta.ToList();

        var claves = existentes.Select(e => Clave(e.Nombre, e.Anio)).ToHashSet();
        var nuevos = juegos.Where(j => !claves.Contains(Clave(j.Nombre, j.Anio))).ToList();
        return (nuevos, juegos.Count - nuevos.Count);
    }

    private static string Clave(string nombre, int? anio) => $"{nombre.Trim().ToLowerInvariant()}|{anio}";

    private async Task<int> InsertarPorLotesAsync(IVideojuegoRepositorio repo, List<Videojuego> juegos, CancellationToken ct)
    {
        int insertadas = 0;
        foreach (var lote in juegos.Chunk(_opciones.TamanoLote))
        {
            insertadas += await repo.InsertarLoteAsync(lote, ct);
        }
        return insertadas;
    }
}
