
using RA1.Maui.Views;

namespace RA1.Maui;

public partial class AppShell : Shell
{
    public AppShell(
        LoginPage loginPage,
        VideojuegosPage videojuegosPage,
        ChatPage chatPage)
    {
        InitializeComponent();

        Items.Clear();

        var pantallaLogin = new ShellContent
        {
            Title = "Iniciar sesión",
            Route = "login",
            Content = loginPage
        };

        var pantallaVideojuegos = new ShellContent
        {
            Title = "Videojuegos",
            Route = "videojuegos",
            Content = videojuegosPage
        };

        var pantallaChat = new ShellContent
        {
            Title = "Chat",
            Route = "chat",
            Content = chatPage
        };

        Items.Add(pantallaLogin);
        Items.Add(pantallaVideojuegos);
        Items.Add(pantallaChat);

        CurrentItem = pantallaLogin;
    }
}


