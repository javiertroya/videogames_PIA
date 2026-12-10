
using RA1.ClientCore;
using RA1.Contracts;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RA1.Wpf.ViewModels;

public class VideojuegosViewModel : INotifyPropertyChanged
{
    private readonly IApiClient _apiClient;

    private List<VideojuegoDto> _todosLosVideojuegos = new();

    public ObservableCollection<VideojuegoDto> Videojuegos { get; } = new();

    private string _textoBusqueda = string.Empty;

    public string TextoBusqueda
    {
        get => _textoBusqueda;
        set
        {
            if (_textoBusqueda != value)
            {
                _textoBusqueda = value;
                OnPropertyChanged();
                AplicarFiltro();
            }
        }
    }

    public VideojuegosViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task CargarVideojuegosAsync()
    {
        var resultado = await _apiClient.ListarAsync(1, 100, null);

        _todosLosVideojuegos = resultado.Elementos.ToList();

        AplicarFiltro();
    }


    public void AnadirVideojuego(VideojuegoDto videojuego)
    {
        int nuevoId = _todosLosVideojuegos.Count == 0
            ? 1
            : _todosLosVideojuegos.Max(j => j.Id) + 1;

        var nuevoVideojuego = videojuego with { Id = nuevoId };

        _todosLosVideojuegos.Add(nuevoVideojuego);

        AplicarFiltro();
    }




    private void AplicarFiltro()
    {
        var filtrados = _todosLosVideojuegos
            .Where(j => j.Nombre.Contains(
                TextoBusqueda,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        Videojuegos.Clear();

        foreach (var videojuego in filtrados)
        {
            Videojuegos.Add(videojuego);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? nombre = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }
}
