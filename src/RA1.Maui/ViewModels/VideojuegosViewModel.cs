
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using RA1.Contracts;
using System.Collections.ObjectModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RA1.Maui.ViewModels;

public partial class VideojuegosViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;

    public ObservableCollection<VideojuegoDto> Videojuegos { get; } = new();

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    [ObservableProperty]
    private VideojuegoDto? videojuegoSeleccionado;

    [ObservableProperty]
    private int paginaActual = 1;

    [ObservableProperty]
    private int totalPaginas = 1;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string error = string.Empty;

    private const int TamanoPagina = 10;

    public VideojuegosViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [RelayCommand]
    public async Task CargarAsync()
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;

            var resultado = await _apiClient.ListarAsync(
                PaginaActual,
                TamanoPagina,
                TextoBusqueda);

            Videojuegos.Clear();

            foreach (var videojuego in resultado.Elementos)
            {
                Videojuegos.Add(videojuego);
            }

            TotalPaginas = Math.Max(1, resultado.TotalPaginas);
        }
        catch (Exception ex)
        {
            Error = "No se pudieron cargar los videojuegos: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task BuscarAsync()
    {
        PaginaActual = 1;
        await CargarAsync();
    }

    [RelayCommand]
    private async Task AnteriorAsync()
    {
        if (PaginaActual <= 1)
            return;

        PaginaActual--;
        await CargarAsync();
    }

    [RelayCommand]
    private async Task SiguienteAsync()
    {
        if (PaginaActual >= TotalPaginas)
            return;

        PaginaActual++;
        await CargarAsync();
    }

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (VideojuegoSeleccionado == null)
            return;

        try
        {
            IsBusy = true;
            Error = string.Empty;

            await _apiClient.EliminarAsync(VideojuegoSeleccionado.Id);

            VideojuegoSeleccionado = null;

            await CargarAsync();
        }
        catch (Exception ex)
        {
            Error = "No se pudo eliminar el videojuego: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
