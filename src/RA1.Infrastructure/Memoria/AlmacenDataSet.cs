using System.Data;
using Microsoft.Extensions.Options;
using RA1.Infrastructure.Opciones;

namespace RA1.Infrastructure.Memoria;

/// <summary>
/// DataSet en memoria (modo desconectado) que se guarda en un fichero XML.
/// Es un singleton compartido por todas las peticiones: un DataSet no admite accesos
/// simultáneos, así que toda lectura y escritura pasa por un cerrojo.
/// </summary>
public class AlmacenDataSet
{
    private readonly string _rutaXml;

    // Cerrojo para leer o modificar el DataSet en memoria.
    private readonly object _cerrojo = new();

    // Las escrituras (modificar + guardar en el XML) van de una en una.
    private readonly SemaphoreSlim _semaforoEscritura = new(1, 1);

    private DataSet _datos;

    public AlmacenDataSet(IOptions<PersistenciaOptions> opciones)
    {
        _rutaXml = opciones.Value.RutaXmlMemoria;
        _datos = CrearEsquema();
        CargarDesdeXml();
    }

    /// <summary>Ejecuta una consulta sobre el DataSet con el cerrojo tomado.</summary>
    public T Leer<T>(Func<DataSet, T> consulta)
    {
        lock (_cerrojo)
        {
            return consulta(_datos);
        }
    }

    /// <summary>
    /// Aplica un cambio al DataSet y guarda el XML. Se guarda una copia tomada dentro del
    /// cerrojo, para que las lecturas no esperen mientras se escribe el fichero.
    /// </summary>
    public async Task<T> ModificarAsync<T>(Func<DataSet, T> cambio, CancellationToken ct = default)
    {
        await _semaforoEscritura.WaitAsync(ct);
        try
        {
            T resultado;
            DataSet copia;
            lock (_cerrojo)
            {
                resultado = cambio(_datos);
                copia = _datos.Copy();
            }

            await GuardarAsync(copia, ct);
            return resultado;
        }
        finally
        {
            _semaforoEscritura.Release();
        }
    }

    /// <summary>Vuelve a leer el XML (lo usa el servidor MCP, que es otro proceso).</summary>
    public async Task RecargarAsync(CancellationToken ct = default)
    {
        await _semaforoEscritura.WaitAsync(ct);
        try
        {
            CargarDesdeXml();
        }
        finally
        {
            _semaforoEscritura.Release();
        }
    }

    private void CargarDesdeXml()
    {
        if (!File.Exists(_rutaXml)) return;

        var nuevoDs = CrearEsquema();
        nuevoDs.ReadXml(_rutaXml, XmlReadMode.IgnoreSchema);

        lock (_cerrojo)
        {
            _datos = nuevoDs;
        }
    }

    private async Task GuardarAsync(DataSet copia, CancellationToken ct)
    {
        var directorio = Path.GetDirectoryName(_rutaXml);
        if (!string.IsNullOrEmpty(directorio))
            Directory.CreateDirectory(directorio);

        // Se escribe en un temporal y se renombra: quien lea el XML nunca ve un fichero a medias.
        var temporal = $"{_rutaXml}.tmp";
        await Task.Run(() => copia.WriteXml(temporal, XmlWriteMode.WriteSchema), ct);
        File.Move(temporal, _rutaXml, overwrite: true);
    }

    private static DataSet CrearEsquema()
    {
        var ds = new DataSet("RA1DataSet");

        var tVideojuegos = new DataTable("Videojuegos");
        var colIdV = tVideojuegos.Columns.Add("Id", typeof(int));
        colIdV.AutoIncrement = true;
        colIdV.AutoIncrementSeed = 1;
        colIdV.AutoIncrementStep = 1;
        tVideojuegos.PrimaryKey = [colIdV];

        tVideojuegos.Columns.Add("Nombre", typeof(string));
        tVideojuegos.Columns.Add("Anio", typeof(int)).AllowDBNull = true;
        tVideojuegos.Columns.Add("Genero", typeof(string)).AllowDBNull = true;
        tVideojuegos.Columns.Add("Editora", typeof(string)).AllowDBNull = true;
        tVideojuegos.Columns.Add("VentasNA", typeof(decimal));
        tVideojuegos.Columns.Add("VentasEU", typeof(decimal));
        tVideojuegos.Columns.Add("VentasJP", typeof(decimal));
        tVideojuegos.Columns.Add("VentasOtras", typeof(decimal));
        tVideojuegos.Columns.Add("VentasGlobales", typeof(decimal));

        var tUsuarios = new DataTable("Usuarios");
        var colIdU = tUsuarios.Columns.Add("Id", typeof(int));
        colIdU.AutoIncrement = true;
        colIdU.AutoIncrementSeed = 1;
        colIdU.AutoIncrementStep = 1;
        tUsuarios.PrimaryKey = [colIdU];

        tUsuarios.Columns.Add("NombreUsuario", typeof(string));
        tUsuarios.Columns.Add("PasswordHash", typeof(string));
        tUsuarios.Columns.Add("Rol", typeof(string));
        tUsuarios.Columns.Add("FechaAlta", typeof(DateTime));

        ds.Tables.Add(tVideojuegos);
        ds.Tables.Add(tUsuarios);
        return ds;
    }
}
