using rolezindesktop.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace rolezindesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /* botoes da sidebar */
        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new HomeView();
        }

        private void BtnUsuario_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new UsuarioView();

        }

        private void BtnPublicacao_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new PublicacaoView();
        }

        private void BtnLocal_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new LocalView();
        }

        private void BtnDenuncia_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DenunciaView();
        }

        private void BtnEvento_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new EventoView();
        }
        
        private void BtnCometario_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new ComentarioView();
        }

        
    }
}