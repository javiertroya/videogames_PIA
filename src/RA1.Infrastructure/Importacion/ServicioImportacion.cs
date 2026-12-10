using System.Diagnostics;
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

    public async Task<ImportacionResultado> ImportarAsync(DestinoImportacion destino, CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var (juegos, descartadas) = await _lector.LeerAsync(ct);

        var clave = destino == DestinoImportacion.Memoria ? "Memoria" : "MySql";
        var repo = _sp.GetRequiredKeyedService<IVideojuegoRepositorio>(clave);

        int insertadas = 0;
        foreach (var lote in juegos.Chunk(_opciones.TamanoLote))
        {
            insertadas += await repo.InsertarLoteAsync(lote, ct);
        }

        sw.Stop();
        return new ImportacionResultado(destino, insertadas, descartadas, sw.Elapsed);
    }

    public async Task<ImportacionResultado> MigrarMemoriaAMySqlAsync(CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        var repoMemoria = _sp.GetRequiredKeyedService<IVideojuegoRepositorio>("Memoria");
        var repoMySql = _sp.GetRequiredKeyedService<IVideojuegoRepositorio>("MySql");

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

        int insertadas = 0;
        foreach (var lote in todosEnMemoria.Chunk(_opciones.TamanoLote))
        {
            insertadas += await repoMySql.InsertarLoteAsync(lote, ct);
        }

        sw.Stop();
        return new ImportacionResultado(DestinoImportacion.MySql, insertadas, 0, sw.Elapsed);
    }
}