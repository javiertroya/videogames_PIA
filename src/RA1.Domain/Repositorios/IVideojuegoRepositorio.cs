using RA1.Domain.Entidades;

namespace RA1.Domain.Repositorios;

/// <summary>
/// Contrato de persistencia de videojuegos. La API y el servidor MCP dependen solo de esta
/// interfaz (principio abierto/cerrado): las implementaciones DataSet y EF Core se añaden
/// en RA1.Infrastructure sin tocar a quien la consume.
/// </summary>
public interface IVideojuegoRepositorio
{
    Task<PaginaResultado<Videojuego>> ListarAsync(int pagina, int tamano, string? texto, CancellationToken ct = default);

    Task<Videojuego?> ObtenerAsync(int id, CancellationToken ct = default);

    Task<Videojuego> CrearAsync(Videojuego videojuego, CancellationToken ct = default);

    Task<bool> ActualizarAsync(Videojuego videojuego, CancellationToken ct = default);

    Task<bool> EliminarAsync(int id, CancellationToken ct = default);

    /// <summary>Inserción masiva usada por la importación del CSV de Kaggle.</summary>
    Task<int> InsertarLoteAsync(IEnumerable<Videojuego> lote, CancellationToken ct = default);

    /// <summary>Punto de partida para las consultas LINQ de las herramientas MCP.</summary>
    IQueryable<Videojuego> Consultar();
}
