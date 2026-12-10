using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using RA1.Api.Seguridad;
using RA1.Domain.Entidades;
using RA1.Domain.Repositorios;

namespace RA1.Api.Arranque;

public static class SiembraAdminExtensions
{
    /// <summary>
    /// Crea el usuario administrador en la persistencia activa si no existe.
    /// Sin contraseña configurada la API arranca igualmente, pero sin administrador.
    /// </summary>
    public static async Task SembrarAdminAsync(this WebApplication app)
    {
        await using var ambito = app.Services.CreateAsyncScope();
        var servicios = ambito.ServiceProvider;
        var opciones = servicios.GetRequiredService<IOptions<AdminInicialOptions>>().Value;
        var usuarios = servicios.GetRequiredService<IUsuarioRepositorio>();
        var ct = app.Lifetime.ApplicationStopping;

        var existente = await usuarios.ObtenerPorNombreAsync(opciones.NombreUsuario, ct);
        if (existente is not null)
        {
            if (existente.Rol != Roles.Admin)
                app.Logger.LogWarning("El usuario {Usuario} ya existe, pero no tiene rol Admin.", opciones.NombreUsuario);
            return;
        }

        if (string.IsNullOrWhiteSpace(opciones.Password))
        {
            app.Logger.LogWarning("No se ha creado el administrador: falta AdminInicial:Password en user-secrets.");
            return;
        }

        var admin = new Usuario { NombreUsuario = opciones.NombreUsuario, Rol = Roles.Admin };
        admin.PasswordHash = servicios.GetRequiredService<IPasswordHasher<Usuario>>().HashPassword(admin, opciones.Password);
        await usuarios.CrearAsync(admin, ct);

        app.Logger.LogInformation("Creado el usuario administrador {Usuario}.", admin.NombreUsuario);
    }
}
