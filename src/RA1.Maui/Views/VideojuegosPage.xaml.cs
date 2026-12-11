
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

        var pagina = _serviceProvider.GetRequiredService<DetalleVideojuegoPage>();

        var detalleViewModel =
            (DetalleVideojuegoViewModel)pagina.BindingContext;

        detalleViewModel.Cargar(_viewModel.VideojuegoSeleccionado);

        await Navigation.PushModalAsync(new NavigationPage(pagina));
    }

    private async void Chat_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//chat");
    }
}

