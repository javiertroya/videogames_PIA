
using Microsoft.UI.Xaml;

namespace RA1.Maui.WinUI
{
    public partial class App : MauiWinUIApplication
    {
        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp()
            => global::RA1.Maui.MauiProgram.CreateMauiApp();
    }
}
