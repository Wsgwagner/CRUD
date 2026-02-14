using Microsoft.Data.SqlClient;
using System.Windows;

namespace UI
{
    public partial class Cadastro : Window
    {
        // Use a mesma string de conexão
        string strCon = (@"Server=TQR216780\SQLEXPRESS;Database=BancoWpf;User Id=tds2;Password=tds123;");


        public Cadastro()
        {
            InitializeComponent();
        }

        private void btnCadastro(object sender, RoutedEventArgs e)
        {
            // 1. Validação Básica
            if (boxPass.Password != boxReptPass.Password)
            {
                MessageBox.Show("As senhas não coincidem!");
                return;
            }

            if (string.IsNullOrWhiteSpace(boxNome.Text) || string.IsNullOrWhiteSpace(boxEmail.Text))
            {
                MessageBox.Show("Por favor, preencha todos os campos.");
                return;
            }

            // 2. Inserção no Banco
            using (SqlConnection con = new SqlConnection(strCon))
            {
                try
                {
                    con.Open();
                    string sql = "INSERT INTO Usuarios (Nome, Email, Senha) VALUES (@Nome, @Email, @Senha)";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@Nome", boxNome.Text);
                    cmd.Parameters.AddWithValue("@Email", boxEmail.Text);
                    cmd.Parameters.AddWithValue("@Senha", boxPass.Password);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Usuário cadastrado com sucesso!");
                    LimparCampos();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Erro ao salvar no banco: " + ex.Message);
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

            ListaUsuarios telaLista = new ListaUsuarios();
            telaLista.ShowDialog();
        }


        private void LimparCampos()
        {
            boxNome.Clear();
            boxEmail.Clear();
            boxPass.Clear();
            boxReptPass.Clear();
        }
    }
}