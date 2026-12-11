
using Microsoft.Extensions.DependencyInjection;
using RA1.Maui.ViewModels;

namespace RA1.Maui.Views;

public partial class VideojuegosPage : ContentPage
{
    private readonly VideojuegosViewModel _viewModel;
    private readonly IServiceProvider _serviceProvider;

    public VideojuegosPage(
        VideojuegosViewModel viewModel,
        IServiceProvider serviceProvider)
    {
        InitializeComponent();

        _viewModel = viewModel;
        _serviceProvider = serviceProvider;

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarAsync();
    }

    private async void VerEditar_Clicked(object sender, EventArgs e)
    {
        if (_viewModel.VideojuegoSeleccionado == null)
        {
            await DisplayAlert(
                "Aviso",
                "Selecciona primero un videojuego.",
                "Aceptar");

            return;
        }

        var videojuego = _viewModel.VideojuegoSeleccionado;
        await AbrirDetalleAsync(vm => vm.Cargar(videojuego));
    }

    private async void Nuevo_Clicked(object sender, EventArgs e)
    {
        await AbrirDetalleAsync(vm => vm.PrepararNuevo());
    }

    // Abre la página de detalle (alta o edición) y recarga la lista al cerrarla.
    private async Task AbrirDetalleAsync(Action<DetalleVideojuegoViewModel> preparar)
    {
        var pagina = _serviceProvider.GetRequiredService<DetalleVideojuegoPage>();
        preparar((DetalleVideojuegoViewModel)pagina.BindingContext);

        pagina.Disappearing += async (_, _) => await _viewModel.CargarAsync();

        await Navigation.PushModalAsync(new NavigationPage(pagina));
    }

    private async void Chat_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//chat");
    }
}

