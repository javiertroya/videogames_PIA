
using RA1.Wpf.ViewModels;
using System.Windows.Controls;

namespace RA1.Wpf.Views;

public partial class ConfiguracionView : UserControl
{
    private readonly ConfiguracionViewModel _viewModel;

    public ConfiguracionView(ConfiguracionViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        Loaded += async (_, _) =>
        {
            await _viewModel.CargarCommand.ExecuteAsync(null);
        };
    }
}
