using System.Data;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Infrastructure.Memoria;

public class DataSetUsuarioRepositorio : IUsuarioRepositorio
{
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

    public Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default)
    {
        var fila = _almacen.TablaUsuarios.AsEnumerable()
            .FirstOrDefault(r => string.Equals(r.Field<string>("NombreUsuario"), nombreUsuario, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(fila is null ? null : Mapear(fila));
    }

    public async Task<Usuario> CrearAsync(Usuario usuario, CancellationToken ct = default)
    {
        var fila = _almacen.TablaUsuarios.NewRow();
        fila["NombreUsuario"] = usuario.NombreUsuario;
        fila["PasswordHash"] = usuario.PasswordHash;
        fila["Rol"] = usuario.Rol;
        fila["FechaAlta"] = usuario.FechaAlta;

        _almacen.TablaUsuarios.Rows.Add(fila);
        usuario.Id = fila.Field<int>("Id");

        await _almacen.GuardarAsync(ct);
        return usuario;
    }

    public Task<bool> ExisteAsync(string nombreUsuario, CancellationToken ct = default)
    {
        bool existe = _almacen.TablaUsuarios.AsEnumerable()
            .Any(r => string.Equals(r.Field<string>("NombreUsuario"), nombreUsuario, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(existe);
    }
}