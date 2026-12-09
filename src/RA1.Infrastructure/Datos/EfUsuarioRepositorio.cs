using Microsoft.EntityFrameworkCore;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Infrastructure.Datos;

public class EfUsuarioRepositorio : IUsuarioRepositorio
{
    private readonly AppDbContext _db;

    public EfUsuarioRepositorio(AppDbContext db) => _db = db;

    public async Task<Usuario?> ObtenerPorNombreAsync(string nombreUsuario, CancellationToken ct = default)
        => await _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);

    public async Task<Usuario> CrearAsync(Usuario usuario, CancellationToken ct = default)
    {
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(ct);
        return usuario;
    }

    public async Task<bool> ExisteAsync(string nombreUsuario, CancellationToken ct = default)
        => await _db.Usuarios.AnyAsync(u => u.NombreUsuario == nombreUsuario, ct);
}