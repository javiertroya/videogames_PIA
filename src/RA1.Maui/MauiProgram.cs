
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
        builder.Services.AddClientCore(options =>
        {
            options.UsarClienteSimulado = true;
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

