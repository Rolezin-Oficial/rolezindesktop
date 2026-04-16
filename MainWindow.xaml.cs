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
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace rolezindesktop
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (!ValidarAcesso())
            {
                RetornarAoLogin();
            }
        }

        private bool ValidarAcesso()
        {
            // 1. Verifica se o token existe nas propriedades globais
            if (Application.Current.Properties["TokenJWT"] is string token)
            {
                try
                {
                    var handler = new JwtSecurityTokenHandler();

                    // Verifica se a string é um JWT bem formado
                    if (!handler.CanReadToken(token)) return false;

                    var jwtToken = handler.ReadJwtToken(token);

                    // 2. Verifica se o token expirou (O seu TokenService da API define 8 horas)
                    if (jwtToken.ValidTo < DateTime.UtcNow)
                    {
                        MessageBox.Show("Sua sessão expirou. Por favor, faça login novamente.");
                        return false;
                    }

                    // 3. Tenta pegar o nome para exibir
                    var nickname = jwtToken.Claims.FirstOrDefault(c => c.Type == "unique_name" || c.Type == "name")?.Value;

                    if (!string.IsNullOrEmpty(nickname))
                    {
                        txtBoasVindas.Text = $"Olá, adm {nickname}. Seja bem-vindo(a)!\nO que vamos fazer hoje?";
                        return true;
                    }
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }
        
        private void RetornarAoLogin()
        {
            // Abre o login novamente
            LoginWindow login = new LoginWindow();
            login.Show();

            // Fecha a janela principal imediatamente
            this.Close();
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