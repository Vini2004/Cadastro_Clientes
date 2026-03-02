using System.Data;
using MySql.Data.MySqlClient;

namespace Curso.Csharp.Cadastro.Clientes
{
    public static class Funcoes
    {

        public static void MsgErro(string msg)
        {
            MessageBox.Show(msg, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void MsgWarning(string msg)
        {
            MessageBox.Show(msg, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static DataTable BuscaSql(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection con = new MySqlConnection("Server=127.0.0.1;Port=3306;Database=base_clientes;User=root;Password="))
                {
                    con.Open();
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MsgErro(ex.Message);
            }
            return dt;
        }

    }
}
