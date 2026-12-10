
using RA1.Wpf.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace RA1.Wpf.Views;

public partial class VideojuegosView : UserControl
{
    private readonly VideojuegosViewModel _viewModel;

    public VideojuegosView(VideojuegosViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += async (_, _) =>
        {
            await _viewModel.CargarVideojuegosAsync();
        };
    }

    private void NuevoVideojuego_Click(object sender, RoutedEventArgs e)
    {
        var ventana = new NuevoVideojuegoView
        {
            Owner = Window.GetWindow(this)
        };

        if (ventana.ShowDialog() == true &&
            ventana.VideojuegoCreado is not null)
        {
            _viewModel.AnadirVideojuego(ventana.VideojuegoCreado);

            MessageBox.Show(
                "El videojuego se ha añadido correctamente.",
                "Videojuego añadido",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    private async void Actualizar_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _viewModel.CargarVideojuegosAsync();

            MessageBox.Show(
                "El catálogo se ha actualizado correctamente.",
                "Actualización",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"No se ha podido actualizar el catálogo: {ex.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
