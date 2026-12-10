
using RA1.Contracts;
using System.Globalization;
using System.Windows;

namespace RA1.Wpf.Views;

public partial class NuevoVideojuegoView : Window
{
    public VideojuegoDto? VideojuegoCreado { get; private set; }

    public NuevoVideojuegoView()
    {
        InitializeComponent();
    }

    private void Guardar_Click(object sender, RoutedEventArgs e)
    {
        // Comprobar el nombre
        if (string.IsNullOrWhiteSpace(NombreTextBox.Text))
        {
            MessageBox.Show("Debes introducir el nombre del videojuego.",
                "Dato obligatorio", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Comprobar el año
        int? anio = null;

        if (!string.IsNullOrWhiteSpace(AnioTextBox.Text))
        {
            if (!int.TryParse(AnioTextBox.Text, out int anioIntroducido))
            {
                MessageBox.Show("El año debe ser un número entero.",
                    "Dato incorrecto", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            anio = anioIntroducido;
        }

        // Comprobar las ventas
        if (!LeerVentas(VentasNATextBox.Text, out decimal ventasNA) ||
            !LeerVentas(VentasEUTextBox.Text, out decimal ventasEU) ||
            !LeerVentas(VentasJPTextBox.Text, out decimal ventasJP) ||
            !LeerVentas(VentasOtrasTextBox.Text, out decimal ventasOtras))
        {
            MessageBox.Show("Las ventas deben ser números válidos.",
                "Dato incorrecto", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        // Crear videojuego
        VideojuegoCreado = new VideojuegoDto(
            0,
            NombreTextBox.Text.Trim(),
            anio,
            GeneroTextBox.Text.Trim(),
            EditoraTextBox.Text.Trim(),
            ventasNA,
            ventasEU,
            ventasJP,
            ventasOtras,
            ventasNA + ventasEU + ventasJP + ventasOtras
        );

        DialogResult = true;
    }

    private bool LeerVentas(string texto, out decimal ventas)
    {
        texto = texto.Trim().Replace(',', '.');

        return decimal.TryParse(
            texto,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out ventas
        ) && ventas >= 0;
    }
}
