
using RA1.Wpf.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace RA1.Wpf.Views;

public partial class MasterVideojuegos : UserControl
{
    private readonly MasterViewModel _viewModel;

    public MasterVideojuegos(MasterViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += async (_, _) =>
        {
            await _viewModel.CargarCommand.ExecuteAsync(null);
        };
    }

    // Dar de alta un videojuego nuevo (Detail en modo alta).
    private async void Nuevo_Click(object sender, RoutedEventArgs e)
    {
        var ventana = new NuevoVideojuegoView
        {
            Owner = Window.GetWindow(this)
        };

        if (ventana.ShowDialog() != true || ventana.VideojuegoCreado is null)
            return;

        try
        {
            var creado = await _viewModel.CrearVideojuegoAsync(ventana.VideojuegoCreado);

            MessageBox.Show(
                $"Se ha dado de alta «{creado.Nombre}» con el ID {creado.Id}.",
                "Alta",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "No se pudo dar de alta el videojuego: " + ex.Message,
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    // Mostrar información del videojuego seleccionado.
    private void Ver_Click(object sender, RoutedEventArgs e)
    {
        var videojuego = _viewModel.VideojuegoSeleccionado;

        if (videojuego == null)
        {
            MessageBox.Show(
                "Selecciona un videojuego primero.",
                "Aviso",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        MessageBox.Show(
            $"ID: {videojuego.Id}\n" +
            $"Nombre: {videojuego.Nombre}\n" +
            $"Año: {videojuego.Anio}\n" +
            $"Género: {videojuego.Genero}\n" +
            $"Editora: {videojuego.Editora}\n\n" +
            $"Ventas NA: {videojuego.VentasNA}\n" +
            $"Ventas EU: {videojuego.VentasEU}\n" +
            $"Ventas JP: {videojuego.VentasJP}\n" +
            $"Otras ventas: {videojuego.VentasOtras}\n" +
            $"Ventas globales: {videojuego.VentasGlobales}",
            "Detalles del videojuego",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    // Abrir el formulario de edición.
    private async void Editar_Click(object sender, RoutedEventArgs e)
    {
        var videojuego = _viewModel.VideojuegoSeleccionado;

        if (videojuego == null)
        {
            MessageBox.Show(
                "Selecciona un videojuego primero.",
                "Aviso",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var detalle = new DetalleVideojuegoView(videojuego);

        var ventana = new Window
        {
            Title = "Editar videojuego",
            Content = detalle,
            Width = 600,
            Height = 650,
            Owner = Window.GetWindow(this),
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.CanResize
        };

        if (ventana.ShowDialog() == true &&
            detalle.VideojuegoModificado != null)
        {
            try
            {
                await _viewModel.ActualizarVideojuegoAsync(
                    detalle.VideojuegoModificado);

                MessageBox.Show(
                    "El videojuego se ha actualizado correctamente.",
                    "Actualización",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo actualizar el videojuego: " + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }

    // Eliminar el videojuego seleccionado.
    private async void Eliminar_Click(object sender, RoutedEventArgs e)
    {
        var videojuego = _viewModel.VideojuegoSeleccionado;

        if (videojuego == null)
        {
            MessageBox.Show(
                "Selecciona un videojuego primero.",
                "Aviso",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var resultado = MessageBox.Show(
            $"¿Seguro que quieres eliminar '{videojuego.Nombre}'?",
            "Confirmar eliminación",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (resultado == MessageBoxResult.Yes)
        {
            await _viewModel.EliminarVideojuegoAsync(videojuego.Id);
        }
    }
}

