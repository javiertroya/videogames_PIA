
using AvalonDock.Layout;
using RA1.Wpf.Views;
using System.Linq;
using System.Windows;

namespace RA1.Wpf;

public partial class MainWindow : Window
{
    private readonly MasterVideojuegos _masterVideojuegos;
    private readonly ConfiguracionView _configuracionView;
    private readonly ChatView _chatView;

    public MainWindow(
        MasterVideojuegos masterVideojuegos,
        ConfiguracionView configuracionView,
        ChatView chatView)
    {
        InitializeComponent();

        _masterVideojuegos = masterVideojuegos;
        _configuracionView = configuracionView;
        _chatView = chatView;
    }

    private void Videojuegos_Click(object sender, RoutedEventArgs e)
    {
        AbrirDocumento("Videojuegos", _masterVideojuegos);
    }

    private void Configuracion_Click(object sender, RoutedEventArgs e)
    {
        AbrirDocumento("Configuración", _configuracionView);
    }

    private void Chat_Click(object sender, RoutedEventArgs e)
    {
        AbrirDocumento("Chat", _chatView);
    }

    private void AbrirDocumento(string titulo, object contenido)
    {
        var layout = GestorDocumentos.Layout;

        var documentoExistente = layout
            .Descendents()
            .OfType<LayoutDocument>()
            .FirstOrDefault(d => d.Title == titulo);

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
            Title = titulo,
            Content = contenido,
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
