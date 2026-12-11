
using RA1.Wpf.ViewModels;
using System.Windows.Controls;

namespace RA1.Wpf.Views;

public partial class ChatView : UserControl
{
    private readonly ChatViewModel _viewModel;

    public ChatView(ChatViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;
    }
}
