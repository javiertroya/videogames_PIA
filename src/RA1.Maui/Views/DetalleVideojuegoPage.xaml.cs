
using RA1.Maui.ViewModels;

namespace RA1.Maui.Views;

public partial class DetalleVideojuegoPage : ContentPage
{
    public DetalleVideojuegoPage(DetalleVideojuegoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
