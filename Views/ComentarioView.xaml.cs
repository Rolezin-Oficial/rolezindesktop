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
    public class MockComentario
    {
        public int Id { get; set; }
        public string Autor { get; set; } = string.Empty;
        public string Conteudo { get; set; } = string.Empty;
        public string Alvo { get; set; } = string.Empty;
        public string Data { get; set; } = string.Empty;
    }

    public partial class ComentarioView : UserControl
    {
        public ComentarioView()
        {
            InitializeComponent();
            CarregarMocks();
        }

        private void CarregarMocks()
        {
            var mocks = new List<MockComentario>
            {
                new MockComentario { Id = 1, Autor = "@Marcela", Conteudo = "Amei o evento!!", Alvo = "Post #12", Data = "20/04/2026" },
                new MockComentario { Id = 2, Autor = "@BotAnonimo", Conteudo = "Compre seguidores barats x1y", Alvo = "Post #44", Data = "21/04/2026" },
                new MockComentario { Id = 3, Autor = "@LucasT", Conteudo = "O lugar estava fechado :(", Alvo = "Local #3", Data = "22/04/2026" }
            };
            dgComentarios.ItemsSource = mocks;
            dgComentarios.Tag = mocks;
        }

        private void BtnPesquisar_Click(object sender, RoutedEventArgs e)
        {
            if (dgComentarios.Tag is List<MockComentario> listaOriginal)
            {
                var query = txtPesquisa.Text.ToLower();
                dgComentarios.ItemsSource = listaOriginal.Where(c => c.Autor.ToLower().Contains(query) || c.Conteudo.ToLower().Contains(query)).ToList();
            }
        }

        private void BtnTodos_Click(object sender, RoutedEventArgs e)
        {
            txtPesquisa.Text = string.Empty;
            if (dgComentarios.Tag is List<MockComentario> listaOriginal)
                dgComentarios.ItemsSource = listaOriginal;
        }
    }
}
