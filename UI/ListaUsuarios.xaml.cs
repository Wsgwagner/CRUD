using System;
using System.Collections.Generic;
using System.Windows;
using Microsoft.Data.SqlClient;
using Dominio; // Referência ao seu projeto de Dominio 

namespace UI
{
    public partial class ListaUsuarios : Window
    {
        string strCon = (@"Server=TQR216780\SQLEXPRESS;Database=BancoWpf;User Id=tds2;Password=tds123;");

        public ListaUsuarios()
        {
            InitializeComponent();
            CarregarUsuarios();
        }

        // Função para salvar as edições feitas no Grid
        private void btnSalvar_Click(object sender, RoutedEventArgs e)
        {
            var lista = dgUsuarios.ItemsSource as List<Usuario>;
            if (lista == null) return;

            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    foreach (var user in lista)
                    {
                        string sql = "UPDATE Usuarios SET Nome=@Nome, Email=@Email, Senha=@Senha WHERE Id=@Id";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.Parameters.AddWithValue("@Nome", user.Nome);
                        cmd.Parameters.AddWithValue("@Email", user.Email);
                        cmd.Parameters.AddWithValue("@Senha", user.Senha ?? "");
                        cmd.Parameters.AddWithValue("@Id", user.Id);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Todas as alterações foram salvas no SQL Server!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar dados: " + ex.Message);
                }
            }
        }

        // Função para deletar um usuário
        private void btnExcluir_Click(object sender, RoutedEventArgs e)
        {
            var selecionado = dgUsuarios.SelectedItem as Usuario;
            if (selecionado == null)
            {
                MessageBox.Show("Selecione um usuário na tabela primeiro.");
                return;
            }

            if (MessageBox.Show($"Deseja excluir {selecionado.Nome}?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(strCon))
                {
                    con.Open();
                    string sql = "DELETE FROM Usuarios WHERE Id=@Id";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@Id", selecionado.Id);
                    cmd.ExecuteNonQuery();
                }

                CarregarUsuarios(); // Recarrega a lista após excluir
            }
        }


        private void CarregarUsuarios()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    // Buscando todos os campos necessários para o DataGrid
                    string sql = "SELECT Id, Nome, Email, Senha FROM Usuarios";
                    SqlCommand cmd = new SqlCommand(sql, con);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Usuario
                            {
                                // Certifique-se que a ordem aqui bate com o SELECT (0, 1, 2, 3)
                                Id = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Email = reader.GetString(2),
                                // Trata o campo Senha caso ele esteja nulo no banco
                                Senha = reader.IsDBNull(3) ? "" : reader.GetString(3)
                            });
                        }
                    }
                    // Vincula a lista ao DataGrid para exibição
                    dgUsuarios.ItemsSource = lista;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar dados do SQL Server: " + ex.Message);
                }
            }
        }
        private void btnFechar_Click(object sender, RoutedEventArgs e) => this.Close();
        private void dgUsuarios_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) { }
    }
}