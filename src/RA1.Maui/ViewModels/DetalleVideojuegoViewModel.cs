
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
    [ObservableProperty] private string titulo = "Editar videojuego";

    /// <summary>Id 0 = alta de un videojuego nuevo; si no, edición.</summary>
    public bool EsNuevo => Id == 0;

    /// <summary>Deja el formulario vacío para dar de alta un videojuego.</summary>
    public void PrepararNuevo()
    {
        Id = 0;
        Nombre = Anio = Genero = Editora = string.Empty;
        VentasNA = VentasEU = VentasJP = VentasOtras = "0";
        VentasGlobales = "0";
        Titulo = "Nuevo videojuego";
        Error = string.Empty;
    }

    public void Cargar(VideojuegoDto videojuego)
    {
        Titulo = "Editar videojuego";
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

        if (!LeerVentas(VentasNA, out decimal na) ||
            !LeerVentas(VentasEU, out decimal eu) ||
            !LeerVentas(VentasJP, out decimal jp) ||
            !LeerVentas(VentasOtras, out decimal otras))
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

            // Las ventas globales son la suma de las regionales.
            decimal globales = na + eu + jp + otras;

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

            string aviso;
            if (EsNuevo)
            {
                var creado = await _apiClient.CrearAsync(videojuego);
                aviso = $"Se ha dado de alta con el ID {creado.Id}.";
            }
            else
            {
                await _apiClient.ActualizarAsync(Id, videojuego);
                aviso = "Los cambios se han guardado correctamente.";
            }

            await Shell.Current.DisplayAlert("Guardado", aviso, "Aceptar");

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

    // Acepta coma o punto como separador decimal.
    private static bool LeerVentas(string texto, out decimal valor) =>
        decimal.TryParse(
            texto.Trim().Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out valor) && valor >= 0;

    [RelayCommand]
    private async Task CancelarAsync()
    {
        await Shell.Current.Navigation.PopModalAsync();
    }
}
