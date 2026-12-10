
using AvalonDock.Layout;
using RA1.Wpf.Views;
using System.Linq;
using System.Windows;

namespace RA1.Wpf;

public partial class MainWindow : Window
{
    private readonly MasterVideojuegos _masterVideojuegos;

    public MainWindow(MasterVideojuegos masterVideojuegos)
    {
        InitializeComponent();

        _masterVideojuegos = masterVideojuegos;
    }

    private void Videojuegos_Click(object sender, RoutedEventArgs e)
    {
        var layout = GestorDocumentos.Layout;

        var documentoExistente = layout
            .Descendents()
            .OfType<LayoutDocument>()
            .FirstOrDefault(d => d.Title == "Videojuegos");

        if (documentoExistente != null)
        {
            documentoExistente.IsActive = true;
            return;
        }

        var panelDocumentos = layout
            .Descendents()
            .OfType<LayoutDocumentPane>()
            .FirstOrDefault();

        if (panelDocumentos == null)
            return;

        var documento = new LayoutDocument
        {
            Title = "Videojuegos",
            Content = _masterVideojuegos,
            CanClose = true
        };

        panelDocumentos.Children.Add(documento);
        documento.IsActive = true;
    }

    private void Salir_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
