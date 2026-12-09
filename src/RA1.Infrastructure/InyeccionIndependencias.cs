using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RA1.Domain.Repositorios;
using RA1.Infrastructure.Datos;
using RA1.Infrastructure.Importacion;
using RA1.Infrastructure.Memoria;
using RA1.Infrastructure.Opciones;

namespace RA1.Infrastructure;

public static class InyeccionDependencias
{
    public static IServiceCollection AddPersistencia(this IServiceCollection services, IConfiguration config)
    {
        var cadenaMySql = config.GetConnectionString("MySql")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:MySql en appsettings.json.");

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseMySql(cadenaMySql, new MySqlServerVersion(new Version(8, 4, 0))));

        services.AddSingleton<AlmacenDataSet>();

        // Servicios con clave (Open/Closed)
        services.AddKeyedScoped<IVideojuegoRepositorio, EfVideojuegoRepositorio>("MySql");
        services.AddKeyedScoped<IVideojuegoRepositorio, DataSetVideojuegoRepositorio>("Memoria");

        services.AddKeyedScoped<IUsuarioRepositorio, EfUsuarioRepositorio>("MySql");
        services.AddKeyedScoped<IUsuarioRepositorio, DataSetUsuarioRepositorio>("Memoria");

        // Resolución sin clave según Persistencia:Modo
        services.AddScoped<IVideojuegoRepositorio>(sp =>
        {
            var modo = sp.GetRequiredService<IOptions<PersistenciaOptions>>().Value.Modo;
            return sp.GetRequiredKeyedService<IVideojuegoRepositorio>(modo);
        });

        services.AddScoped<IUsuarioRepositorio>(sp =>
        {
            var modo = sp.GetRequiredService<IOptions<PersistenciaOptions>>().Value.Modo;
            return sp.GetRequiredKeyedService<IUsuarioRepositorio>(modo);
        });

        services.AddScoped<LectorCsvVideojuegos>();
        services.AddScoped<ServicioImportacion>();

        return services;
    }
}