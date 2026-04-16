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

namespace rolezindesktop.Views
{
    public class MockPublicacao
    {
        public int Id { get; set; }
        public string Autor { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int Curtidas { get; set; }
        public string DataCriacao { get; set; } = string.Empty;
    }

    public partial class PublicacaoView : UserControl
    {
        public PublicacaoView()
        {
            InitializeComponent();
            CarregarMocks();
        }

        private void CarregarMocks()
        {
            var mocks = new List<MockPublicacao>
            {
                new MockPublicacao { Id = 1, Autor = "RolezeiroSP", Descricao = "Alguém vai no Ibirapuera hoje?", Curtidas = 45, DataCriacao = "12/04/2026" },
                new MockPublicacao { Id = 2, Autor = "CamilaViagens", Descricao = "Review do novo barzinho na vila madalena", Curtidas = 120, DataCriacao = "13/04/2026" },
                new MockPublicacao { Id = 3, Autor = "JohnCwb", Descricao = "Que frio é esse curitiba", Curtidas = 5, DataCriacao = "15/04/2026" }
            };
            dgPublicacoes.ItemsSource = mocks;
            dgPublicacoes.Tag = mocks;
        }

        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            if (dgPublicacoes.Tag is List<MockPublicacao> listaOriginal)
            {
                var query = txtPesquisa.Text.ToLower();
                dgPublicacoes.ItemsSource = listaOriginal.Where(p => p.Autor.ToLower().Contains(query) || p.Descricao.ToLower().Contains(query)).ToList();
            }
        }

        private void BtnTodos_Click(object sender, RoutedEventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            if (dgPublicacoes.Tag is List<MockPublicacao> listaOriginal)
                dgPublicacoes.ItemsSource = listaOriginal;
        }
    }
}
