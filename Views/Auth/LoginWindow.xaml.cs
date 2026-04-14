using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using rolezindesktop.Models;

namespace rolezindesktop.Views
{
    public partial class LoginWindow : Window
    {
        // Instância única do HttpClient (boa prática)
        private static readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("https://localhost:7086/")
        };

        public LoginWindow()
        {
            InitializeComponent();

            txtEmail.Focus();
        }

        private async void BtnEntrar_Click(object sender, RoutedEventArgs e)
        {
            // 1. Limpar mensagens anteriores e desabilitar botão
            txtStatus.Text = "Autenticando...";
            txtStatus.Foreground = Brushes.White;
            btnEntrar.IsEnabled = false;

            string email = txtEmail.Text;
            string senha = txtSenha.Password;

            // 2. Validação básica de campos
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                MostrarErro("Preencha todos os campos.");
                return;
            }

            try
            {
                // 3. Montar a requisição conforme o AuthController da sua API
                var loginData = new LoginRequest { Email = email, Senha = senha };

                // Rota: api/Auth/login
                var response = await _httpClient.PostAsJsonAsync("api/Auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

                    if (result?.Token != null)
                    {
                        // SUCESSO! Salva o token e muda de tela
                        Application.Current.Properties["TokenJWT"] = result.Token;

                        MainWindow main = new();
                        main.Show();
                        this.Close();
                    }
                }
                else
                {
                    // Erro 401 ou 400 da API
                    MostrarErro("E-mail ou senha incorretos.");
                }
            }
            catch (Exception)
            {
                MostrarErro("Erro ao conectar com o servidor.");
            }
            finally
            {
                btnEntrar.IsEnabled = true;
            }
        }

        private void LinkSolicitacao_Click (object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Funcionalidade de solicitação de acesso ainda não implementada.");
        }

        private void LinkEsqueciSenha_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Funcionalidade de recuperação de senha ainda não implementada.");
        }

        private void MostrarErro(string mensagem)
        {
            txtStatus.Text = mensagem;
            txtStatus.Foreground = Brushes.Red;
            btnEntrar.IsEnabled = true;
        }
    }
}