using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace Curso.Csharp.Cadastro.Clientes
{
    public partial class FrmMenuClientes : Form
    {

        public string pastaFotos = AppDomain.CurrentDomain.BaseDirectory;

        public FrmMenuClientes()
        {
            InitializeComponent();
        }

        private void BtAdd_Click(object sender, EventArgs e)
        {
            FrmCadCliente cliente = new FrmCadCliente();

            cliente.ShowDialog();
        }

        private void FrmMenuClientes_Load(object sender, EventArgs e)
        {
            PesqGenero.Items.Insert(0, "Todos");
            PesqGenero.SelectedIndex = 0;

            PesqEstCivil.Items.Insert(0, "Todos");
            PesqEstCivil.SelectedIndex = 0;

            BuscarClientes();
        }

        private void GridClientes_Sorted(object sender, EventArgs e)
        {
            ReorganizarGridClientes();
        }

        private void ReorganizarGridClientes()
        {
            foreach (DataGridViewRow lin in GridClientes.Rows)
            {
                if (lin.Cells["situacao"].Value.ToString() == "Inativo")
                {
                    lin.DefaultCellStyle.ForeColor = Color.Crimson;
                }

            }
            GridClientes.RowsDefaultCellStyle.BackColor = Color.White;
            GridClientes.AlternatingRowsDefaultCellStyle.BackColor = Color.LightBlue;

            GridClientes.ClearSelection();

            BtEdit.Enabled = false;
        }

        private void GridClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BtEdit.Enabled = true;
        }

        private void BtEdit_Click(object sender, EventArgs e)
        {
            FrmCadCliente frm = new FrmCadCliente();

            frm.TxtId.Text = GridClientes.CurrentRow.Cells["id"].Value.ToString();

            frm.ShowDialog();

            BuscarClientes();
        }

        private void BuscarClientes()
        {
            GridClientes.DataSource = Funcoes.BuscaSql("SELECT * FROM clientes WHERE 1" + GerarCriterios());

            if ((GridClientes.RowCount * 30) + 70 > 492)
                GridClientes.Height = 492;
            else
                GridClientes.Height = (GridClientes.RowCount * 30) + 70;

            ReorganizarGridClientes();

            Rodape();

            if (GridClientes.RowCount == 0)
            {
                LblNadaEncontrado.Visible = true;
            }
            else 
            { 
                LblNadaEncontrado.Visible = false;
            }
        }

        private void PesqCod_TextChanged(object sender, EventArgs e)
        {
            BuscarClientes();
        }

        private void PesqNomeCpfCnpj_TextChanged(object sender, EventArgs e)
        {
            BuscarClientes();
        }
        private void PesqDataNasc_TextChanged(object sender, EventArgs e)
        {
            if (!PesqDataNasc.MaskCompleted)
                return;

            BuscarClientes();
        }

        private void PesqSituacao_CheckedChanged(object sender, EventArgs e)
        {
            BuscarClientes();
        }

        private string GerarCriterios()
        {
            StringBuilder c = new StringBuilder();

            if (PesqCod.Text != string.Empty)
            {
                c.AppendLine(" AND id = " + PesqCod.Text);
            }

            if (PesqNomeCpfCnpj.Text != string.Empty)
            {
                c.AppendLine(" AND (nome LIKE ('%" + PesqNomeCpfCnpj.Text + "%') OR documento LIKE ('%" + PesqNomeCpfCnpj.Text + "%'))");
            }

            if (PesqGenero.Text != string.Empty && PesqGenero.Text.ToString() != "Todos")
            {
                c.AppendLine(" AND genero LIKE  ('" + PesqGenero.Text + "')");
            }


            if (PesqEstCivil.Text != string.Empty && PesqEstCivil.Text.ToString() != "Todos")
            {
                c.AppendLine(" AND estado_civil LIKE ('" + PesqEstCivil.Text + "')");
            }

            if (PesqEnd.Text != string.Empty)
            {
                c.AppendLine(
                    " AND ( " +
                    "cep LIKE ('%" + PesqEnd.Text + "%') " +
                    "OR endereco LIKE ('%" + PesqEnd.Text + "%') " +
                    "OR numero LIKE ('%" + PesqEnd.Text + "%') " +
                    "OR bairro LIKE ('%" + PesqEnd.Text + "%') " +
                    "OR cidade LIKE ('%" + PesqEnd.Text + "%') " +
                    "OR estado LIKE ('%" + PesqEnd.Text + "%') " +
                    ")"
                );
            }

            if (!string.IsNullOrWhiteSpace(PesqDataNasc.Text) &&
                DateTime.TryParseExact(PesqDataNasc.Text.Trim(),
                           new[] { "dd/MM/yyyy", "d/M/yyyy" },
                           CultureInfo.GetCultureInfo("pt-BR"),
                           DateTimeStyles.None,
                           out DateTime parsedNasc))
            {
                c.AppendLine(" AND nasc = '" + parsedNasc.ToString("yyyy-MM-dd") + "'");
            }

            if (!PesqTodos.Checked)
            {
                c.AppendLine(" AND situacao = '" + (PesqAtivo.Checked ? "Ativo" : "Inativo") + "'");
            }


            return c.ToString();
        }

        private void Rodape()
        {
            LblTotalLocalizado.Text = "Total localizado: " + GridClientes.RowCount;

            int contadorInativo = 0;

            foreach (DataGridViewRow lin in GridClientes.Rows)
            {
                if (lin.Cells["situacao"].Value.ToString() == "Inativo")
                {
                    contadorInativo++;
                }
            }

            LblTotalInativos.Text = "Total inativos: " + contadorInativo;

            LblTotalAtivos.Text = "Total ativos: " + (GridClientes.RowCount - contadorInativo);
        }

        private void GridClientes_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) 
                return;

            var lin = GridClientes.Rows[e.RowIndex];
            
            lin.DefaultCellStyle.BackColor = Color.SkyBlue;

            if (File.Exists(pastaFotos + "Fotos/" + lin.Cells["id"].Value.ToString() + ".png"))
                lin.Cells["foto"].Value = Image.FromFile(pastaFotos + "Fotos/" + lin.Cells["id"].Value.ToString() + ".png");
            else
                lin.Cells["foto"].Value = Properties.Resources.avatar_1577909_640;

        }

        private void GridClientes_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            GridClientes.Rows[e.RowIndex].DefaultCellStyle.BackColor = 
               e.RowIndex % 2 == 0 ? Color.White : Color.LightBlue;

            GridClientes.Rows[e.RowIndex].Cells["foto"].Value = null;
        }
    }
}
