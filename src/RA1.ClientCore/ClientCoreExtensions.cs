
using Microsoft.Extensions.DependencyInjection;

namespace RA1.ClientCore;

/// <summary>
/// Métodos de extensión para registrar los servicios de ClientCore.
/// </summary>
public static class ClientCoreExtensions
{
    public static IServiceCollection AddClientCore(
        this IServiceCollection services,
        Action<ApiClientOptions>? configurar = null)
    {
        var opciones = new ApiClientOptions();

        configurar?.Invoke(opciones);

        services.AddSingleton(opciones);
        services.AddSingleton<AlmacenToken>();

        if (opciones.UsarClienteSimulado)
        {
            services.AddSingleton<IApiClient, ApiClientSimulado>();
        }
        else
        {
            services.AddTransient<AutorizacionHandler>();

            services.AddHttpClient<IApiClient, ApiClient>(cliente =>
            {
                cliente.BaseAddress = new Uri(opciones.BaseUrl);

                // Las consultas al LLM local pueden tardar varios minutos: el límite por
                // defecto de HttpClient (100 s) las cortaría antes que la propia API.
                cliente.Timeout = TimeSpan.FromMinutes(5);
            })
            .AddHttpMessageHandler<AutorizacionHandler>();
        }

        return services;
    }
}
