
using Microsoft.Extensions.Logging;
using RA1.ClientCore;
using RA1.Maui.ViewModels;
using RA1.Maui.Views;

namespace RA1.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Cliente API
        // Cliente real contra RA1.Api. Desde el emulador de Android, el PC (donde corre la
        // API) se alcanza en 10.0.2.2; en Windows, en localhost.
        builder.Services.AddClientCore(options =>
        {
#if ANDROID
            options.BaseUrl = "http://10.0.2.2:5078";
#else
            options.BaseUrl = "http://localhost:5078";
#endif
            options.UsarClienteSimulado = false;
        });

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<VideojuegosViewModel>();
        builder.Services.AddTransient<DetalleVideojuegoViewModel>();
        builder.Services.AddTransient<ChatViewModel>();

        // Páginas
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<VideojuegosPage>();
        builder.Services.AddTransient<DetalleVideojuegoPage>();
        builder.Services.AddTransient<ChatPage>();

        // Navegación
        builder.Services.AddSingleton<AppShell>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

