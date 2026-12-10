
using RA1.Contracts;
using System.Windows;
using System.Windows.Controls;

namespace RA1.Wpf.Views;

public partial class DetalleVideojuegoView : UserControl
{
    private readonly VideojuegoDto _videojuegoOriginal;

    public VideojuegoDto? VideojuegoModificado { get; private set; }

    public DetalleVideojuegoView(VideojuegoDto videojuego)
    {
        InitializeComponent();

        _videojuegoOriginal = videojuego;

        DataContext = new VideojuegoEdicion
        {
            Id = videojuego.Id,
            Nombre = videojuego.Nombre,
            Anio = videojuego.Anio,
            Genero = videojuego.Genero,
            Editora = videojuego.Editora,
            VentasNA = videojuego.VentasNA,
            VentasEU = videojuego.VentasEU,
            VentasJP = videojuego.VentasJP,
            VentasOtras = videojuego.VentasOtras,
            VentasGlobales = videojuego.VentasGlobales
        };
    }

    private void Cancelar_Click(object sender, RoutedEventArgs e)
    {
        var ventana = Window.GetWindow(this);
        ventana?.Close();
    }

    private void Guardar_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not VideojuegoEdicion datos)
            return;

        if (string.IsNullOrWhiteSpace(datos.Nombre))
        {
            MessageBox.Show(
                "El nombre del videojuego es obligatorio.",
                "Validación",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        VideojuegoModificado = new VideojuegoDto(
            datos.Id,
            datos.Nombre,
            datos.Anio,
            datos.Genero,
            datos.Editora,
            datos.VentasNA,
            datos.VentasEU,
            datos.VentasJP,
            datos.VentasOtras,
            datos.VentasNA + datos.VentasEU + datos.VentasJP + datos.VentasOtras
        );

        var ventana = Window.GetWindow(this);

        if (ventana != null)
            ventana.DialogResult = true;
    }
}

public class VideojuegoEdicion
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? Anio { get; set; }
    public string? Genero { get; set; }
    public string? Editora { get; set; }
    public decimal VentasNA { get; set; }
    public decimal VentasEU { get; set; }
    public decimal VentasJP { get; set; }
    public decimal VentasOtras { get; set; }
    public decimal VentasGlobales { get; set; }
}
