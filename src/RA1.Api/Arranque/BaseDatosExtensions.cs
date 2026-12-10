using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RA1.Infrastructure.Datos;
using RA1.Infrastructure.Opciones;

namespace RA1.Api.Arranque;

public static class BaseDatosExtensions
{
    /// <summary>
    /// Aplica las migraciones pendientes para que las tablas existan sin pasos manuales.
    /// En modo MySql un fallo detiene el arranque; en modo Memoria solo se avisa, porque
    /// la API puede funcionar sin MySQL (no se podrá importar ni migrar hacia él).
    /// </summary>
    public static async Task AplicarMigracionesAsync(this WebApplication app)
    {
        await using var ambito = app.Services.CreateAsyncScope();
        var modo = ambito.ServiceProvider.GetRequiredService<IOptions<PersistenciaOptions>>().Value.Modo;
        var db = ambito.ServiceProvider.GetRequiredService<AppDbContext>();

        try
        {
            await db.Database.MigrateAsync(app.Lifetime.ApplicationStopping);
        }
        catch (Exception ex) when (modo == "Memoria")
        {
            app.Logger.LogWarning(ex, "MySQL no está disponible; la API sigue en modo Memoria.");
        }
        catch (Exception ex)
        {
            app.Logger.LogCritical(ex, "No se pudo preparar MySQL. ¿Está arrancado? Prueba con: docker compose up -d");
            throw;
        }
    }
}
