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
    public class MockLocal
    {
        public int Id { get; set; }
        public string NomeLocal { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Avaliacao { get; set; } = string.Empty;
    }

    public partial class LocalView : UserControl
    {
        public LocalView()
        {
            InitializeComponent();
            CarregarMocks();
        }

        private void CarregarMocks()
        {
            var mocks = new List<MockLocal>
            {
                new MockLocal { Id = 1, NomeLocal = "Parque Ibirapuera", Endereco = "Av. Pedro Álvares Cabral", Categoria = "Parque", Avaliacao = "4.8" },
                new MockLocal { Id = 2, NomeLocal = "Allianz Parque", Endereco = "Av. Francisco Matarazzo, 1705", Categoria = "Estádio", Avaliacao = "4.9" },
                new MockLocal { Id = 3, NomeLocal = "Pizzaria Baggio", Endereco = "Rua Salve Jorge, 11", Categoria = "Restaurante", Avaliacao = "4.5" }
            };
            dgLocais.ItemsSource = mocks;
            dgLocais.Tag = mocks;
        }

        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            if (dgLocais.Tag is List<MockLocal> listaOriginal)
            {
                var query = txtPesquisa.Text.ToLower();
                dgLocais.ItemsSource = listaOriginal.Where(l => l.NomeLocal.ToLower().Contains(query) || l.Categoria.ToLower().Contains(query)).ToList();
            }
        }

        private void BtnTodos_Click(object sender, RoutedEventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            if (dgLocais.Tag is List<MockLocal> listaOriginal)
                dgLocais.ItemsSource = listaOriginal;
        }
    }
}
