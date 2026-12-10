using System.Xml;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Options;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;
using RA1.Infrastructure.Memoria;
using RA1.Infrastructure.Opciones;

namespace RA1.McpServer.Herramientas;

/// <summary>
/// Punto de acceso a los datos para las herramientas. En modo Memoria vuelve a leer el XML
/// antes de cada consulta, porque quien lo modifica es otro proceso (la API).
/// </summary>
public class ConsultaVideojuegos(
    IVideojuegoRepositorio repositorio,
    AlmacenDataSet almacen,
    IOptions<PersistenciaOptions> opciones)
{
    public async Task<IQueryable<Videojuego>> ObtenerAsync(CancellationToken ct)
    {
        if (opciones.Value.Modo == "Memoria")
        {
            try
            {
                await almacen.RecargarAsync(ct);
            }
            catch (Exception ex) when (ex is IOException or XmlException)
            {
                // La API podía estar guardando el fichero en ese instante: se reintenta una vez.
                await Task.Delay(200, ct);
                await almacen.RecargarAsync(ct);
            }
        }

        return repositorio.Consultar();
    }
}

/// <summary>
/// Ejecutan la consulta de forma asíncrona con EF Core, y de forma normal sobre el DataSet
/// (que ya está en memoria y no admite los métodos asíncronos de EF).
/// </summary>
public static class ConsultaExtensions
{
    public static async Task<List<T>> AListaAsync<T>(this IQueryable<T> consulta, CancellationToken ct) =>
        consulta.Provider is IAsyncQueryProvider ? await consulta.ToListAsync(ct) : consulta.ToList();

    public static async Task<int> ContarAsync<T>(this IQueryable<T> consulta, CancellationToken ct) =>
        consulta.Provider is IAsyncQueryProvider ? await consulta.CountAsync(ct) : consulta.Count();
}
