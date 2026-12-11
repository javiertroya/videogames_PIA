
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RA1.ClientCore;
using RA1.Wpf.Views;
using RA1.Wpf.ViewModels;
using System.Windows;

namespace RA1.Wpf;

public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Cliente real contra RA1.Api (perfil http de Visual Studio).
                // El cliente simulado solo se usó para maquetar las pantallas sin API.
                services.AddClientCore(options =>
                {
                    options.BaseUrl = "http://localhost:5078";
                    options.UsarClienteSimulado = false;
                });

                services.AddSingleton<MainWindow>();

                // Login
                services.AddTransient<LoginViewModel>();
                services.AddTransient<LoginWindow>();

                // Videojuegos
                services.AddTransient<VideojuegosViewModel>();
                services.AddTransient<MasterViewModel>();
                services.AddTransient<VideojuegosView>();
                services.AddTransient<MasterVideojuegos>();

                // Configuración
                services.AddTransient<ConfiguracionViewModel>();
                services.AddTransient<ConfiguracionView>();

                // Chat
                services.AddTransient<ChatViewModel>();
                services.AddTransient<ChatView>();
            })
            .Build();

        await _host.StartAsync();

        var login = _host.Services.GetRequiredService<LoginWindow>();
        bool accesoCorrecto = login.ShowDialog() == true;

        if (accesoCorrecto)
        {
            var ventana = _host.Services.GetRequiredService<MainWindow>();
            MainWindow = ventana;
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            ventana.Show();
        }
        else
        {
            Shutdown();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }

        base.OnExit(e);
    }
}
