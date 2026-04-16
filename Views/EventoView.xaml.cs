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
    public class MockEvento
    {
        public int Id { get; set; }
        public string NomeEvento { get; set; } = string.Empty;
        public string Organizador { get; set; } = string.Empty;
        public string DataEvento { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public partial class EventoView : UserControl
    {
        public EventoView()
        {
            InitializeComponent();
            CarregarMocks();
        }

        private void CarregarMocks()
        {
            var mocks = new List<MockEvento>
            {
                new MockEvento { Id = 1, NomeEvento = "Encontro de Motos clássicas", Organizador = "@MotoClubeSP", DataEvento = "20/05/2026", Status = "Ativo" },
                new MockEvento { Id = 2, NomeEvento = "Festa da Uva", Organizador = "@Prefeitura", DataEvento = "10/06/2026", Status = "Adiado" },
                new MockEvento { Id = 3, NomeEvento = "Hackathon Rolezin", Organizador = "@DevTeam", DataEvento = "30/08/2026", Status = "Pendente" }
            };
            dgEventos.ItemsSource = mocks;
            dgEventos.Tag = mocks;
        }

        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            if (dgEventos.Tag is List<MockEvento> listaOriginal)
            {
                var query = txtPesquisa.Text.ToLower();
                dgEventos.ItemsSource = listaOriginal.Where(evt => evt.NomeEvento.ToLower().Contains(query) || evt.Organizador.ToLower().Contains(query)).ToList();
            }
        }

        private void BtnTodos_Click(object sender, RoutedEventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            if (dgEventos.Tag is List<MockEvento> listaOriginal)
                dgEventos.ItemsSource = listaOriginal;
        }
    }
}
