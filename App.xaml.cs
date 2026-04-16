using System.Configuration;
using System.Data;
using System.Windows;
using rolezindesktop.Views;

namespace rolezindesktop
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            MainWindow mainWindow = new ();
            mainWindow.Show();
        }
    }
}
