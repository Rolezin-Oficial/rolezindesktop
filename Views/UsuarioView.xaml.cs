using System;
using System.Collections.Generic;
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

using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using rolezindesktop.Models;

namespace rolezindesktop.Views
{
    public partial class UsuarioView : UserControl
    {
        private static readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5209/") // Rota atualizada para a porta da rolezinapi real
        };

        public UsuarioView()
        {
            InitializeComponent();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Application.Current.Properties["TokenJWT"] is string token)
                {
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    
                    var response = await _httpClient.GetAsync("api/Admin/todos-perfis");
                    if (response.IsSuccessStatusCode)
                    {
                        var usuarios = await response.Content.ReadFromJsonAsync<List<PerfilResponse>>();
                        if (usuarios != null)
                        {
                            dgUsuarios.ItemsSource = usuarios;
                            // Armazena a listagem original na tag para facilitar o filtro sem nova requisição
                            dgUsuarios.Tag = usuarios; 
                        }
                    }
                    else
                    {
                        MessageBox.Show("Você não possui nível de acesso de Administrador.", "Sem Permissão");
                    }
                }
                else
                {
                    MessageBox.Show("Sessão inválida. O token JWT não foi encontrado.", "Erro");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível conectar com o servidor: {ex.Message}");
            }
        }

        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            if (dgUsuarios.Tag is List<PerfilResponse> listaOriginal)
            {
                var query = txtPesquisa.Text.ToLower();
                var filtrados = listaOriginal.Where(u => u.Nickname.ToLower().Contains(query) || u.Biografia?.ToLower().Contains(query) == true).ToList();
                dgUsuarios.ItemsSource = filtrados;
            }
        }

        private void BtnTodos_Click(object sender, RoutedEventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            if (dgUsuarios.Tag is List<PerfilResponse> listaOriginal)
            {
                dgUsuarios.ItemsSource = listaOriginal;
            }
        }
    }
}
