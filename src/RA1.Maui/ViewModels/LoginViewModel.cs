
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using RA1.Contracts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RA1.Maui.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;
    private readonly AlmacenToken _almacenToken;

    public LoginViewModel(
        IApiClient apiClient,
        AlmacenToken almacenToken)
    {
        _apiClient = apiClient;
        _almacenToken = almacenToken;
    }

    [ObservableProperty]
    private string nombreUsuario = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string error = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [RelayCommand]
    private async Task EntrarAsync()
    {
        if (string.IsNullOrWhiteSpace(NombreUsuario) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Error = "Introduce tu usuario y contraseña.";
            return;
        }

        try
        {
            IsBusy = true;
            Error = string.Empty;

            var respuesta = await _apiClient.LoginAsync(
                new LoginRequest(NombreUsuario, Password));

            _almacenToken.GuardarToken(respuesta.Token);

            await Shell.Current.GoToAsync("//videojuegos");
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task RegistrarseAsync()
    {
        if (string.IsNullOrWhiteSpace(NombreUsuario) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Error = "Introduce un usuario y una contraseña.";
            return;
        }

        try
        {
            IsBusy = true;
            Error = string.Empty;

            var respuesta = await _apiClient.RegistroAsync(
                new RegistroRequest(NombreUsuario, Password));

            _almacenToken.GuardarToken(respuesta.Token);

            await Shell.Current.GoToAsync("//videojuegos");
        }
        catch (Exception ex)
        {
            Error = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
