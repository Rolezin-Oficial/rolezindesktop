using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using rolezindesktop.Models; // Para obter PerfilResponse

namespace rolezindesktop.Views
{
    public partial class HomeView : UserControl
    {
        private static readonly HttpClient _httpClient = new()
        {
            BaseAddress = new Uri("http://localhost:5209/")
        };

        public HomeView()
        {
            InitializeComponent();
            CarregarKPIs();
        }

        private async void CarregarKPIs()
        {
            // Carrega a métrica real da API para compor o Dashboard (Apenas uma chamada rápida para contar o arranjo)
            if (Application.Current.Properties["TokenJWT"] is string token)
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                try
                {
                    var response = await _httpClient.GetAsync("api/Admin/todos-perfis");
                    if (response.IsSuccessStatusCode)
                    {
                        var usuarios = await response.Content.ReadFromJsonAsync<List<PerfilResponse>>();
                        if (usuarios != null)
                        {
                            txtContagemUsuarios.Text = usuarios.Count.ToString();
                        }
                    }
                }
                catch { txtContagemUsuarios.Text = "Erro"; }
            }
        }

        private async void BtnUsuariosCard_Click(object sender, RoutedEventArgs e)
        {
            dgHome.ItemsSource = null; // Limpa para resetar as colunas
            if (Application.Current.Properties["TokenJWT"] is string token)
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                try
                {
                    var response = await _httpClient.GetAsync("api/Admin/todos-perfis");
                    if (response.IsSuccessStatusCode)
                    {
                        var usuarios = await response.Content.ReadFromJsonAsync<List<PerfilResponse>>();
                        dgHome.ItemsSource = usuarios;
                    }
                    else
                    {
                        MessageBox.Show("Você não possui permissão para ver os Usuários.", "Cuidado");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro de conexão na Home:\n" + ex.Message);
                }
            }
        }

        private void BtnDenunciasCard_Click(object sender, RoutedEventArgs e)
        {
            dgHome.ItemsSource = null;
            // Carregando o Mock (em app real puxaríamos da API)
            var pendentes = new List<MockDenuncia>
            {
                new MockDenuncia { Id = 1, IdDenunciante = "@AnaLima", IdDenunciado = "@BotSpam92", Motivo = "Spam nos comentários", Status = "Pendente" },
                new MockDenuncia { Id = 3, IdDenunciante = "@User123", IdDenunciado = "@LocalFalso", Motivo = "Conta com nome de comércio se passando por real", Status = "Pendente" }
            };
            dgHome.ItemsSource = pendentes;
        }

        private void BtnEventosCard_Click(object sender, RoutedEventArgs e)
        {
            dgHome.ItemsSource = null;
            var ativos = new List<MockEvento>
            {
                new MockEvento { Id = 1, NomeEvento = "Encontro de Motos clássicas", Organizador = "@MotoClubeSP", DataEvento = "20/05/2026", Status = "Ativo" }
            };
            dgHome.ItemsSource = ativos;
        }
    }
}
