
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using RA1.Contracts;
using System.Collections.ObjectModel;

namespace RA1.Wpf.ViewModels;

public partial class MasterViewModel : ObservableObject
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

    public MasterViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    // Cargar videojuegos.
    [RelayCommand]
    private async Task CargarAsync()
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

    // Buscar videojuegos.
    [RelayCommand]
    private async Task BuscarAsync()
    {
        PaginaActual = 1;
        await CargarAsync();
    }

    // Ir a la página anterior.
    [RelayCommand]
    private async Task AnteriorAsync()
    {
        if (PaginaActual <= 1)
            return;

        PaginaActual--;
        await CargarAsync();
    }

    // Ir a la página siguiente.
    [RelayCommand]
    private async Task SiguienteAsync()
    {
        if (PaginaActual >= TotalPaginas)
            return;

        PaginaActual++;
        await CargarAsync();
    }

    // Eliminar un videojuego.
    public async Task EliminarVideojuegoAsync(int id)
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;

            await _apiClient.EliminarAsync(id);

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

    // Dar de alta un videojuego en la API y recargar la lista.
    public async Task<VideojuegoDto> CrearVideojuegoAsync(VideojuegoDto videojuego)
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;

            var creado = await _apiClient.CrearAsync(videojuego);

            await CargarAsync();
            return creado;
        }
        catch (Exception ex)
        {
            Error = "No se pudo dar de alta el videojuego: " + ex.Message;
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Actualizar un videojuego.
    public async Task ActualizarVideojuegoAsync(VideojuegoDto videojuego)
    {
        try
        {
            IsBusy = true;
            Error = string.Empty;

            await _apiClient.ActualizarAsync(videojuego.Id, videojuego);

            await CargarAsync();
        }
        catch (Exception ex)
        {
            Error = "No se pudo actualizar el videojuego: " + ex.Message;
            throw;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
