
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using RA1.Contracts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RA1.Wpf.ViewModels;

public partial class ConfiguracionViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;

    [ObservableProperty]
    private ConfiguracionDto? configuracion;

    [ObservableProperty]
    private string mensaje = string.Empty;

    [ObservableProperty]
    private string error = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    public ConfiguracionViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;
            Configuracion = await _apiClient.ObtenerConfiguracionAsync();
        }
        catch (Exception ex)
        {
            Error = "No se pudo cargar la configuración: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ImportarMemoriaAsync()
    {
        await ImportarAsync(DestinoImportacion.Memoria);
    }

    [RelayCommand]
    private async Task ImportarMySqlAsync()
    {
        await ImportarAsync(DestinoImportacion.MySql);
    }

    private async Task ImportarAsync(DestinoImportacion destino)
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;
            Mensaje = string.Empty;

            var resultado = await _apiClient.ImportarAsync(destino);

            Mensaje = $"Importación completada. Insertadas: {resultado.Insertadas}. " +
                      $"Descartadas: {resultado.Descartadas}. " +
                      $"Duración: {resultado.Duracion.TotalSeconds:F2} segundos.";

            await CargarAsync();
        }
        catch (Exception ex)
        {
            Error = "No se pudo realizar la importación: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task MigrarAsync()
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;
            Mensaje = string.Empty;

            var resultado = await _apiClient.MigrarAsync();

            Mensaje = $"Migración completada. Insertadas: {resultado.Insertadas}. " +
                      $"Descartadas: {resultado.Descartadas}. " +
                      $"Duración: {resultado.Duracion.TotalSeconds:F2} segundos.";

            await CargarAsync();
        }
        catch (Exception ex)
        {
            Error = "No se pudo realizar la migración: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
