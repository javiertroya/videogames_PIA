
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RA1.ClientCore;
using RA1.Contracts;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RA1.Maui.ViewModels;

public partial class DetalleVideojuegoViewModel : ObservableObject
{
    private readonly IApiClient _apiClient;

    public DetalleVideojuegoViewModel(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [ObservableProperty] private int id;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string anio = string.Empty;
    [ObservableProperty] private string genero = string.Empty;
    [ObservableProperty] private string editora = string.Empty;
    [ObservableProperty] private string ventasNA = string.Empty;
    [ObservableProperty] private string ventasEU = string.Empty;
    [ObservableProperty] private string ventasJP = string.Empty;
    [ObservableProperty] private string ventasOtras = string.Empty;
    [ObservableProperty] private string ventasGlobales = string.Empty;
    [ObservableProperty] private string error = string.Empty;
    [ObservableProperty] private bool isBusy;

    public void Cargar(VideojuegoDto videojuego)
    {
        Id = videojuego.Id;
        Nombre = videojuego.Nombre;
        Anio = videojuego.Anio?.ToString() ?? string.Empty;
        Genero = videojuego.Genero ?? string.Empty;
        Editora = videojuego.Editora ?? string.Empty;
        VentasNA = videojuego.VentasNA.ToString(CultureInfo.InvariantCulture);
        VentasEU = videojuego.VentasEU.ToString(CultureInfo.InvariantCulture);
        VentasJP = videojuego.VentasJP.ToString(CultureInfo.InvariantCulture);
        VentasOtras = videojuego.VentasOtras.ToString(CultureInfo.InvariantCulture);
        VentasGlobales = videojuego.VentasGlobales.ToString(CultureInfo.InvariantCulture);
        Error = string.Empty;
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            Error = "El nombre es obligatorio.";
            return;
        }

        if (!string.IsNullOrWhiteSpace(Anio) &&
            !int.TryParse(Anio, out _))
        {
            Error = "El año debe ser un número válido.";
            return;
        }

        if (!decimal.TryParse(VentasNA, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal na) ||
            !decimal.TryParse(VentasEU, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal eu) ||
            !decimal.TryParse(VentasJP, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal jp) ||
            !decimal.TryParse(VentasOtras, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal otras))
        {
            Error = "Las ventas deben ser números válidos.";
            return;
        }

        try
        {
            IsBusy = true;
            Error = string.Empty;

            int? anioValor = string.IsNullOrWhiteSpace(Anio)
                ? null
                : int.Parse(Anio);

            decimal globales = decimal.TryParse(
                VentasGlobales,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal valorGlobales)
                    ? valorGlobales
                    : na + eu + jp + otras;

            var videojuego = new VideojuegoDto(
                Id,
                Nombre.Trim(),
                anioValor,
                string.IsNullOrWhiteSpace(Genero) ? null : Genero,
                string.IsNullOrWhiteSpace(Editora) ? null : Editora,
                na,
                eu,
                jp,
                otras,
                globales
            );

            await _apiClient.ActualizarAsync(Id, videojuego);

            await Shell.Current.DisplayAlert(
                "Guardado",
                "Los cambios se han guardado correctamente.",
                "Aceptar"
            );

            await Shell.Current.Navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            Error = "No se pudo guardar: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelarAsync()
    {
        await Shell.Current.Navigation.PopModalAsync();
    }
}
