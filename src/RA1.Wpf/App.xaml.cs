
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RA1.ClientCore;
using System.Windows;

namespace RA1.Wpf;

public partial class App : Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddClientCore(options =>
                {
                    options.UsarClienteSimulado = true;
                });

                services.AddSingleton<MainWindow>();
            })
            .Build();

        await _host.StartAsync();

        var ventana = _host.Services.GetRequiredService<MainWindow>();
        ventana.Show();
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
