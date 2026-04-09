using rolezindesktop.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace rolezindesktop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Instancia a sua janela de Login
            LoginWindow loginWindow = new LoginWindow();

            // Exibe a janela de login
            loginWindow.Show();
        }
    }
}
