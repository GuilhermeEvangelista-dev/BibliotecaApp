using System;
using System.Windows.Forms;
using WindowsFormsApp.Models;
using WindowsFormsApp.Services;

namespace WindowsFormsApp
{
    public partial class Form1 : Form
    {
        Biblioteca biblioteca = new Biblioteca();
        Leitor leitorAtual;

        public Form1()
        {
            InitializeComponent();
        }

        // 📚 Adicionar livro
        private void btnAdicionarLivro_Click(object sender, EventArgs e)
        {
            Livro livro = new Livro
            {
                Titulo = txtTitulo.Text,
                Autor = txtAutor.Text,
                Disponivel = true
            };

            biblioteca.AdicionarLivro(livro);

            AtualizarTabela();

            MessageBox.Show("Livro Adicionado!");
        }

        // 👤 Definir leitor
        private void btnCriarLeitor_Click(object sender, EventArgs e)
        {
            leitorAtual = new Leitor
            {
                Nome = txtNomeLeitor.Text
            };

            MessageBox.Show("Leitor criado!");
            txtNomeLeitor.Clear();
        }

        // 📦 Emprestar livro
        private void btnEmprestar_Click(object sender, EventArgs e)
        {
            if (leitorAtual == null)
            {
                MessageBox.Show("Crie um leitor primeiro!");
                return;
            }

            if (dgvLivros.CurrentRow != null)
            {
                Livro livroSelecionado = (Livro)dgvLivros.CurrentRow.DataBoundItem;

                bool sucesso = biblioteca.EmprestarLivro(livroSelecionado, leitorAtual);

                if (sucesso)
                    MessageBox.Show("Livro emprestado!");
                else
                    MessageBox.Show("Livro já está emprestado!");

                AtualizarTabela();
            }
        }

        // 🔄 Atualizar tabela
        private void AtualizarTabela()
        {
            dgvLivros.DataSource = null;
            dgvLivros.DataSource = biblioteca.ListarLivros();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void txtAutor_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}