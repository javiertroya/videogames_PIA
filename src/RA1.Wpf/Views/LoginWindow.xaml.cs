
using RA1.Wpf.ViewModels;
using System.Windows;

namespace RA1.Wpf.Views;

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _viewModel;

    public LoginWindow(LoginViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        DataContext = _viewModel;

        _viewModel.LoginCorrecto += LoginViewModel_LoginCorrecto;
    }

    private void Entrar_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.NombreUsuario = UsuarioTextBox.Text;
        _viewModel.Password = PasswordBox.Password;

        _viewModel.EntrarCommand.Execute(null);
    }

    private void Registrarse_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.NombreUsuario = UsuarioTextBox.Text;
        _viewModel.Password = PasswordBox.Password;

        _viewModel.RegistrarseCommand.Execute(null);
    }

    private void LoginViewModel_LoginCorrecto()
    {
        DialogResult = true;
    }
}
