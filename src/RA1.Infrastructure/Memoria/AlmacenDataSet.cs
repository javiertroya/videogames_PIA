using System.Data;
using Microsoft.Extensions.Options;
using RA1.Infrastructure.Opciones;

namespace RA1.Infrastructure.Memoria;

public class AlmacenDataSet
{
    private readonly string _rutaXml;
    private readonly SemaphoreSlim _semaforo = new(1, 1);

    public DataSet Datos { get; private set; }
    public DataTable TablaVideojuegos => Datos.Tables["Videojuegos"]!;
    public DataTable TablaUsuarios => Datos.Tables["Usuarios"]!;

    public AlmacenDataSet(IOptions<PersistenciaOptions> opciones)
    {
        _rutaXml = opciones.Value.RutaXmlMemoria;
        Datos = CrearEsquema();
        CargarSincrono();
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

    private void CargarSincrono()
    {
        if (!File.Exists(_rutaXml)) return;

        var nuevoDs = CrearEsquema();
        nuevoDs.ReadXml(_rutaXml, XmlReadMode.IgnoreSchema);
        Datos = nuevoDs;
    }

    public async Task RecargarAsync(CancellationToken ct = default)
    {
        await _semaforo.WaitAsync(ct);
        try
        {
            CargarSincrono();
        }
        finally
        {
            _semaforo.Release();
        }
    }

    public async Task GuardarAsync(CancellationToken ct = default)
    {
        await _semaforo.WaitAsync(ct);
        try
        {
            var directorio = Path.GetDirectoryName(_rutaXml);
            if (!string.IsNullOrEmpty(directorio))
                Directory.CreateDirectory(directorio);

            var temporal = $"{_rutaXml}.tmp";
            await Task.Run(() => Datos.WriteXml(temporal, XmlWriteMode.WriteSchema), ct);
            File.Move(temporal, _rutaXml, overwrite: true);
        }
        finally
        {
            _semaforo.Release();
        }
    }
}