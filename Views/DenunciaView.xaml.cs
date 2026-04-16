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
    public class MockDenuncia
    {
        public int Id { get; set; }
        public string IdDenunciante { get; set; } = string.Empty;
        public string IdDenunciado { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public partial class DenunciaView : UserControl
    {
        public DenunciaView()
        {
            InitializeComponent();
            CarregarMocks();
        }

        private void CarregarMocks()
        {
            var mocks = new List<MockDenuncia>
            {
                new MockDenuncia { Id = 1, IdDenunciante = "@AnaLima", IdDenunciado = "@BotSpam92", Motivo = "Spam nos comentários", Status = "Pendente" },
                new MockDenuncia { Id = 2, IdDenunciante = "@Felipe90", IdDenunciado = "@HaterOficial", Motivo = "Discurso de ódio no evento", Status = "Resolvido" },
                new MockDenuncia { Id = 3, IdDenunciante = "@User123", IdDenunciado = "@LocalFalso", Motivo = "Conta com nome de comércio se passando por real", Status = "Pendente" }
            };
            dgDenuncias.ItemsSource = mocks;
            dgDenuncias.Tag = mocks;
        }

        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            if (dgDenuncias.Tag is List<MockDenuncia> listaOriginal)
            {
                var query = txtPesquisa.Text.ToLower();
                dgDenuncias.ItemsSource = listaOriginal.Where(d => d.IdDenunciado.ToLower().Contains(query) || d.IdDenunciante.ToLower().Contains(query)).ToList();
            }
        }

        private void BtnTodos_Click(object sender, RoutedEventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            if (dgDenuncias.Tag is List<MockDenuncia> listaOriginal)
                dgDenuncias.ItemsSource = listaOriginal;
        }
    }
}
