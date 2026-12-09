using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RA1.Domain.Repositorios;
using RA1.Infrastructure.Datos;

namespace RA1.Infrastructure;

public static class InyeccionDependencias
{
    public static IServiceCollection AddPersistencia(this IServiceCollection services, IConfiguration config)
    {
        var cadenaMySql = config.GetConnectionString("MySql")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:MySql en appsettings.json.");

        services.AddDbContext<AppDbContext>(opt =>
            opt.UseMySql(cadenaMySql, new MySqlServerVersion(new Version(8, 4, 0))));

        services.AddScoped<IVideojuegoRepositorio, EfVideojuegoRepositorio>();
        services.AddScoped<IUsuarioRepositorio, EfUsuarioRepositorio>();

        return services;
    }
}