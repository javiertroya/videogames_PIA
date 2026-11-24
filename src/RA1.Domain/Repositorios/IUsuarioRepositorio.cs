using RA1.Domain.Entidades;

namespace RA1.Domain.Repositorios;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default);

    Task<Usuario> CrearAsync(Usuario usuario, CancellationToken ct = default);

    Task<bool> ExisteAsync(string nombreUsuario, CancellationToken ct = default);
}
