using System.Data;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Infrastructure.Memoria;

public class DataSetUsuarioRepositorio : IUsuarioRepositorio
{
    private const string Tabla = "Usuarios";
    private readonly AlmacenDataSet _almacen;

    public DataSetUsuarioRepositorio(AlmacenDataSet almacen) => _almacen = almacen;

    private static Usuario Mapear(DataRow r) => new()
    {
        Id = r.Field<int>("Id"),
        NombreUsuario = r.Field<string>("NombreUsuario") ?? string.Empty,
        PasswordHash = r.Field<string>("PasswordHash") ?? string.Empty,
        Rol = r.Field<string>("Rol") ?? Roles.Usuario,
        FechaAlta = r.Field<DateTime>("FechaAlta")
    };

    private static DataRow? Buscar(DataSet ds, string nombreUsuario) =>
        ds.Tables[Tabla]!.AsEnumerable().FirstOrDefault(r =>
            string.Equals(r.Field<string>("NombreUsuario"), nombreUsuario, StringComparison.OrdinalIgnoreCase));

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default)
    {
        var usuario = _almacen.Leer(ds => Buscar(ds, nombreUsuario) is { } fila ? Mapear(fila) : null);
        return Task.FromResult(usuario);
    }

    public Task<Usuario> CrearAsync(Usuario usuario, CancellationToken ct = default) =>
        _almacen.ModificarAsync(ds =>
        {
            var tabla = ds.Tables[Tabla]!;
            var fila = tabla.NewRow();
            fila["NombreUsuario"] = usuario.NombreUsuario;
            fila["PasswordHash"] = usuario.PasswordHash;
            fila["Rol"] = usuario.Rol;
            fila["FechaAlta"] = usuario.FechaAlta;

            tabla.Rows.Add(fila);
            usuario.Id = fila.Field<int>("Id");
            return usuario;
        }, ct);

    public Task<bool> ExisteAsync(string nombreUsuario, CancellationToken ct = default) =>
        Task.FromResult(_almacen.Leer(ds => Buscar(ds, nombreUsuario) is not null));
}
