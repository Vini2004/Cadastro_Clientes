using MySql.Data.MySqlClient;
using System.Globalization;
using Newtonsoft.Json;
namespace Curso.Csharp.Cadastro.Clientes
{
    public partial class FrmCadCliente : Form
    {
        private const string strCon = "Server=127.0.0.1;Port=3306;Database=base_clientes;User=root;Password=";
        public string pastaFotos = AppDomain.CurrentDomain.BaseDirectory;
        public FrmCadCliente()
        {
            InitializeComponent();
        }

        private void FrmCadCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SendKeys.Send("{TAB}");
                e.SuppressKeyPress = true;
            }
        }

        private void salvarDados(object sender, EventArgs e)
        {
            const string sql = @"
                INSERT INTO clientes
                    (id, nome, documento, genero, rg, estado_civil, nasc, cep,
                     endereco, numero, bairro, cidade, estado, celular, email, obs, situacao) 
                VALUES
                    (@id, @nome, @documento, @genero, @rg, @estado_civil, @nasc, @cep,
                     @endereco, @numero, @bairro, @cidade, @estado, @celular, @email, @obs, @situacao);
            ";

            var missing = new System.Collections.Generic.List<string>();

            if (string.IsNullOrWhiteSpace(TxtNomeCliente.Text)) missing.Add("Nome");
            if (string.IsNullOrWhiteSpace(TxtDocumento.Text)) missing.Add("Documento");
            if (!(OpM.Checked || OpF.Checked || OpO.Checked)) missing.Add("Gênero");
            if (string.IsNullOrWhiteSpace(TxtRg.Text)) missing.Add("RG");
            if (string.IsNullOrWhiteSpace(CbEstadoCivil.Text)) missing.Add("Estado Civil");

            DateTime nasc;
            if (string.IsNullOrWhiteSpace(DataNasc.Text) ||
                !DateTime.TryParseExact(DataNasc.Text.Trim(),
                                        new[] { "dd/MM/yyyy", "d/M/yyyy" },
                                        CultureInfo.GetCultureInfo("pt-BR"),
                                        DateTimeStyles.None,
                                        out nasc))
            {
                missing.Add("Data Nascimento (inválida)");
            }

            if (string.IsNullOrWhiteSpace(CEP.Text)) missing.Add("CEP");
            if (string.IsNullOrWhiteSpace(TxtEndereco.Text)) missing.Add("Endereço");
            if (string.IsNullOrWhiteSpace(TxtNumEndereco.Text)) missing.Add("Número");
            if (string.IsNullOrWhiteSpace(CbBairro.Text)) missing.Add("Bairro");
            if (string.IsNullOrWhiteSpace(CbCidade.Text)) missing.Add("Cidade");
            if (string.IsNullOrWhiteSpace(CbEstado.Text)) missing.Add("Estado");
            if (string.IsNullOrWhiteSpace(TxtCelular.Text)) missing.Add("Celular");
            if (string.IsNullOrWhiteSpace(TxtEmail.Text)) missing.Add("Email");
            if (string.IsNullOrWhiteSpace(TxtIbs.Text)) missing.Add("Obs");

            if (missing.Count > 0)
            {
                string campos = string.Join(", ", missing);
                Funcoes.MsgWarning("Preencha corretamente os campos obrigatórios:\n" + campos);
                return;
            }

            using (MySqlConnection cn = new MySqlConnection(strCon))
            {
                try
                {
                    cn.Open();

                    using (MySqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = sql;

                        // ID já validado e convertido
                        cmd.Parameters.AddWithValue("@id", DBNull.Value);

                        cmd.Parameters.AddWithValue("@nome", TxtNomeCliente.Text.Trim());
                        cmd.Parameters.AddWithValue("@documento", TxtDocumento.Text.Trim());
                        cmd.Parameters.AddWithValue("@genero", GetGenero());
                        cmd.Parameters.AddWithValue("@rg", TxtRg.Text.Trim());
                        cmd.Parameters.AddWithValue("@estado_civil", CbEstadoCivil.Text.Trim());
                        if (!string.IsNullOrWhiteSpace(DataNasc.Text) &&
                            DateTime.TryParseExact(DataNasc.Text.Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy" }, CultureInfo.GetCultureInfo("pt-BR"), DateTimeStyles.None, out DateTime i))
                        {
                            cmd.Parameters.AddWithValue("@nasc", i);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@nasc", DBNull.Value);
                        }
                        cmd.Parameters.AddWithValue("@cep", CEP.Text.Trim());
                        cmd.Parameters.AddWithValue("@endereco", TxtEndereco.Text.Trim());
                        cmd.Parameters.AddWithValue("@numero", TxtNumEndereco.Text.Trim());
                        cmd.Parameters.AddWithValue("@bairro", CbBairro.Text.Trim());
                        cmd.Parameters.AddWithValue("@cidade", CbCidade.Text.Trim());
                        cmd.Parameters.AddWithValue("@estado", CbEstado.Text.Trim());
                        cmd.Parameters.AddWithValue("@celular", TxtCelular.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", TxtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@obs", TxtIbs.Text.Trim());
                        cmd.Parameters.AddWithValue("@situacao", FlAtivo.Checked ? "Ativo" : "Inativo");

                        cmd.ExecuteNonQuery();

                        cmd.CommandText = "SELECT @@IDENTITY";
                        TxtId.Text = cmd.ExecuteScalar().ToString();
                    }

                    MessageBox.Show("Registro salvo com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    BtSalvar.Text = "Atualizar";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string GetGenero()
        {
            if (OpM.Checked) return "Masculino";
            if (OpF.Checked) return "Feminino";
            if (OpO.Checked) return "Outros";
            return string.Empty;
        }

        private void BtSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtId.Text))
            {
                salvarDados(sender, e);
            }
            else
            {
                atualizarDados(sender, e);
            }
        }

        private void atualizarDados(object sender, EventArgs e)
        {
            // 1. Validar ID
            if (string.IsNullOrWhiteSpace(TxtId.Text) || !int.TryParse(TxtId.Text.Trim(), out int id))
            {
                Funcoes.MsgWarning("ID inválido para atualização.");
                return;
            }

            // 2. Validações dos campos (reaplicar validações do salvarDados)
            var missing = new System.Collections.Generic.List<string>();

            if (string.IsNullOrWhiteSpace(TxtNomeCliente.Text)) missing.Add("Nome");
            if (string.IsNullOrWhiteSpace(TxtDocumento.Text)) missing.Add("Documento");
            if (!(OpM.Checked || OpF.Checked || OpO.Checked)) missing.Add("Gênero");
            if (string.IsNullOrWhiteSpace(TxtRg.Text)) missing.Add("RG");
            if (string.IsNullOrWhiteSpace(CbEstadoCivil.Text)) missing.Add("Estado Civil");

            DateTime nasc;
            if (string.IsNullOrWhiteSpace(DataNasc.Text) ||
                !DateTime.TryParseExact(DataNasc.Text.Trim(),
                                        new[] { "dd/MM/yyyy", "d/M/yyyy" },
                                        CultureInfo.GetCultureInfo("pt-BR"),
                                        DateTimeStyles.None,
                                        out nasc))
            {
                missing.Add("Data Nascimento (inválida)");
            }

            if (string.IsNullOrWhiteSpace(CEP.Text)) missing.Add("CEP");
            if (string.IsNullOrWhiteSpace(TxtEndereco.Text)) missing.Add("Endereço");
            if (string.IsNullOrWhiteSpace(TxtNumEndereco.Text)) missing.Add("Número");
            if (string.IsNullOrWhiteSpace(CbBairro.Text)) missing.Add("Bairro");
            if (string.IsNullOrWhiteSpace(CbCidade.Text)) missing.Add("Cidade");
            if (string.IsNullOrWhiteSpace(CbEstado.Text)) missing.Add("Estado");
            if (string.IsNullOrWhiteSpace(TxtCelular.Text)) missing.Add("Celular");
            if (string.IsNullOrWhiteSpace(TxtEmail.Text)) missing.Add("Email");
            if (string.IsNullOrWhiteSpace(TxtIbs.Text)) missing.Add("Obs");

            if (missing.Count > 0)
            {
                string campos = string.Join(", ", missing);
                Funcoes.MsgWarning("Preencha corretamente os campos obrigatórios:\n" + campos);
                return;
            }

            // 4. SQL UPDATE
            const string sql = @"
                UPDATE clientes SET
                    nome = @nome,
                    documento = @documento,
                    genero = @genero,
                    rg = @rg,
                    estado_civil = @estado_civil,
                    nasc = @nasc,
                    cep = @cep,
                    endereco = @endereco,
                    numero = @numero,
                    bairro = @bairro,
                    cidade = @cidade,
                    estado = @estado,
                    celular = @celular,
                    email = @email,
                    obs = @obs,
                    situacao = @situacao
                WHERE id = @id;
            ";

            using (MySqlConnection cn = new MySqlConnection(strCon))
            {
                try
                {
                    cn.Open();

                    using (MySqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = sql;

                        // Parâmetros
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.Parameters.AddWithValue("@nome", TxtNomeCliente.Text.Trim());
                        cmd.Parameters.AddWithValue("@documento", TxtDocumento.Text.Trim());
                        cmd.Parameters.AddWithValue("@genero", GetGenero());
                        cmd.Parameters.AddWithValue("@rg", TxtRg.Text.Trim());
                        cmd.Parameters.AddWithValue("@estado_civil", CbEstadoCivil.Text.Trim());

                        if (!string.IsNullOrWhiteSpace(DataNasc.Text) &&
                            DateTime.TryParseExact(DataNasc.Text.Trim(),
                                                   new[] { "dd/MM/yyyy", "d/M/yyyy" },
                                                   CultureInfo.GetCultureInfo("pt-BR"),
                                                   DateTimeStyles.None,
                                                   out DateTime parsedNasc))
                        {
                            cmd.Parameters.AddWithValue("@nasc", parsedNasc);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@nasc", DBNull.Value);
                        }

                        cmd.Parameters.AddWithValue("@cep", CEP.Text.Trim());
                        cmd.Parameters.AddWithValue("@endereco", TxtEndereco.Text.Trim());
                        cmd.Parameters.AddWithValue("@numero", TxtNumEndereco.Text.Trim());
                        cmd.Parameters.AddWithValue("@bairro", CbBairro.Text.Trim());
                        cmd.Parameters.AddWithValue("@cidade", CbCidade.Text.Trim());
                        cmd.Parameters.AddWithValue("@estado", CbEstado.Text.Trim());
                        cmd.Parameters.AddWithValue("@celular", TxtCelular.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", TxtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@obs", TxtIbs.Text.Trim());
                        cmd.Parameters.AddWithValue("@situacao", FlAtivo.Checked ? "Ativo" : "Inativo");

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Registro atualizado com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            Funcoes.MsgWarning("Nenhum registro foi atualizado. Verifique o ID informado.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtNovo_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Você deseja criar um novo registro?", "Novo registro", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            LimparCampos();
        }

        private void LimparCampos()
        {
            // TextBoxes
            TxtId.Text = string.Empty;
            TxtNomeCliente.Text = string.Empty;
            TxtDocumento.Text = string.Empty;
            TxtRg.Text = string.Empty;
            TxtEndereco.Text = string.Empty;
            TxtNumEndereco.Text = string.Empty;
            TxtCelular.Text = string.Empty;
            TxtEmail.Text = string.Empty;
            TxtIbs.Text = string.Empty;
            CEP.Text = string.Empty;

            // RadioButtons (Gênero)
            if (OpM != null) OpM.Checked = false;
            if (OpF != null) OpF.Checked = false;
            if (OpO != null) OpO.Checked = false;

            // ComboBoxes
            if (TxtEndereco != null) { TxtEndereco.SelectedIndex = -1; TxtEndereco.Text = string.Empty; }
            if (CbEstadoCivil != null) { CbEstadoCivil.SelectedIndex = -1; CbEstadoCivil.Text = string.Empty; }
            if (CbBairro != null) { CbBairro.SelectedIndex = -1; CbBairro.Text = string.Empty; }
            if (CbCidade != null) { CbCidade.SelectedIndex = -1; CbCidade.Text = string.Empty; }
            if (CbEstado != null) { CbEstado.SelectedIndex = -1; CbEstado.Text = string.Empty; }

            // Data de Nascimento
            if (DataNasc != null) DataNasc.Text = string.Empty;

            // Situação - marcar como ativo por padrão (ajuste conforme desejado)
            if (FlAtivo != null) FlAtivo.Checked = true;

            // Colocar foco no primeiro campo do formulário
            if (TxtNomeCliente != null)
            {
                TxtNomeCliente.Focus();
            }

            BtSalvar.Text = "Salvar";
            pictureBox1.Image = Properties.Resources.avatar_1577909_640;
        }

        private void BtFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void OpCnpj_CheckedChanged(object sender, EventArgs e)
        {
            var mtb = TxtDocumento as System.Windows.Forms.MaskedTextBox;

            if (mtb != null)
            {
                if (OpCnpj.Checked)
                {
                    mtb.Mask = "00,000,000/0000-00";
                    mtb.Text = string.Empty;
                    mtb.Focus();
                    mtb.SelectionStart = 0;
                }
                else if (OpCPF.Checked)
                {
                    mtb.Mask = "000,000,000-00";
                    mtb.Text = string.Empty;
                    mtb.Focus();
                    mtb.SelectionStart = 0;
                }
                else
                {
                    mtb.Mask = string.Empty;
                    mtb.Text = string.Empty;
                    mtb.Focus();
                }
            }
            else
            {
                if (OpCnpj.Checked)
                {
                    TxtDocumento.Text = string.Empty;
                    try { TxtDocumento.MaxLength = 18; } catch { }
                    TxtDocumento.Focus();
                }
                else
                {
                    TxtDocumento.Text = string.Empty;
                    try { TxtDocumento.MaxLength = 20; } catch { }
                    TxtDocumento.Focus();
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Valores de teste
            const string nome = "Cliente Teste";
            const string documentoNumeros = "12345678901"; // 11 dígitos para CPF
            const string rg = "12.345.678-9";
            const string estadoCivil = "Solteiro";
            const string dataNasc = "01/01/1990";
            const string cep = "12345-678";
            const string endereco = "Rua Exemplo";
            const string numero = "100";
            const string bairro = "Bairro Teste";
            const string cidade = "Cidade Exemplo";
            const string estado = "SP";
            const string celular = "(11)91234-5678";
            const string email = "teste@example.com";
            const string obs = "Dados preenchidos automaticamente para testes.";

            // Nome
            if (TxtNomeCliente != null) TxtNomeCliente.Text = nome;

            // Documento (MaskedTextBox ou TextBox)
            var mtb = TxtDocumento as System.Windows.Forms.MaskedTextBox;
            if (mtb != null)
            {
                // Aplicar máscara de CPF (mesma máscara usada no projeto)
                mtb.Mask = "000,000,000-00";
                mtb.Text = documentoNumeros;
            }
            else
            {
                if (TxtDocumento != null)
                {
                    TxtDocumento.Text = documentoNumeros;
                    try { TxtDocumento.MaxLength = 14; } catch { }
                }
            }

            // Gênero - marcar Masculino por padrão
            if (OpM != null) OpM.Checked = true;
            if (OpF != null) OpF.Checked = false;
            if (OpO != null) OpO.Checked = false;

            // RG
            if (TxtRg != null) TxtRg.Text = rg;

            // Estado Civil
            if (CbEstadoCivil != null)
            {
                CbEstadoCivil.Text = estadoCivil;
                try { CbEstadoCivil.SelectedIndex = -1; } catch { }
            }

            // Data de Nascimento
            if (DataNasc != null) DataNasc.Text = dataNasc;

            // CEP
            if (CEP != null) CEP.Text = cep;

            // Endereço e número
            if (TxtEndereco != null) TxtEndereco.Text = endereco;
            if (TxtNumEndereco != null) TxtNumEndereco.Text = numero;

            // Bairro / Cidade / Estado
            if (CbBairro != null) CbBairro.Text = bairro;
            if (CbCidade != null) CbCidade.Text = cidade;
            if (CbEstado != null) CbEstado.Text = estado;

            // Celular / Email / Obs
            if (TxtCelular != null) TxtCelular.Text = celular;
            if (TxtEmail != null) TxtEmail.Text = email;
            if (TxtIbs != null) TxtIbs.Text = obs;

            // Situação - ativo
            if (FlAtivo != null) FlAtivo.Checked = true;

            // Manter TxtId sem alteração (intencionalmente não preenchido)

            // Focar no nome para facilitar testes
            if (TxtNomeCliente != null) TxtNomeCliente.Focus();
        }

        private void DataNasc_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DateTime nasc;
            if (string.IsNullOrWhiteSpace(DataNasc.Text) ||
                !DateTime.TryParseExact(DataNasc.Text.Trim(),
                            new[] { "dd/MM/yyyy", "d/M/yyyy" },
                            CultureInfo.GetCultureInfo("pt-BR"),
                            DateTimeStyles.None,
                            out nasc))
                return;

            try
            {
                DataNasc.Text = Convert.ToDateTime(DataNasc.Text).ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Data de nascimento inválida. Use o formato dd/MM/yyyy.", "Erro de validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DataNasc.Focus();
                e.Cancel = true;
            }
        }

        private void BtAddFoto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtId.Text))
            {
                MessageBox.Show("Salve o cliente antes de salvar a foto", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = "Selecione uma foto",
                    Filter = "Imagens (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|Todos os arquivos (*.*)|*.*"
                };

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(ofd.FileName);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox1.ImageLocation = ofd.FileName;

                    File.Copy(ofd.FileName, pastaFotos + "Fotos/" + TxtId.Text + ".png");
                }
            }
        }

        private void BtRemoverFoto_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtId.Text))
            {
                Funcoes.MsgErro("Não tem foto");
                return;
            }

            if (!File.Exists(pastaFotos + "Fotos/" + TxtId.Text + ".png"))
            {
                Funcoes.MsgErro("Não tem foto");
                return;
            }

            if (MessageBox.Show("Você deseja realmente deletar a foto?", "Novo registro", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            pictureBox1.Image = Properties.Resources.avatar_1577909_640;

            File.Delete(pastaFotos + "Fotos/" + TxtId.Text + ".png");
        }

        private void FrmCadCliente_Load(object sender, EventArgs e)
        {
            TxtEndereco.DataSource = Funcoes.BuscaSql("SELECT DISTINCT endereco FROM clientes WHERE endereco <> '' ORDER BY endereco");
            TxtEndereco.DisplayMember = "endereco";
            TxtEndereco.SelectedIndex = -1;

            CbBairro.DataSource = Funcoes.BuscaSql("SELECT DISTINCT bairro FROM clientes WHERE bairro <> '' ORDER BY bairro");
            CbBairro.DisplayMember = "bairro";
            CbBairro.SelectedIndex = -1;

            CbCidade.DataSource = Funcoes.BuscaSql("SELECT DISTINCT cidade FROM clientes WHERE cidade <> '' ORDER BY cidade");
            CbCidade.DisplayMember = "cidade";
            CbCidade.SelectedIndex = -1;

            //CbEstado.DataSource = Funcoes.BuscaSql("SELECT DISTINCT estado FROM clientes WHERE estado <> '' ORDER BY estado");
            //CbEstado.DisplayMember = "estado";
            //CbEstado.SelectedIndex = -1;

            if (!string.IsNullOrWhiteSpace(TxtId.Text) && int.TryParse(TxtId.Text.Trim(), out int id))
            {
                CarregarClientePorId(id);
            }
        }

        private void CarregarClientePorId(int id)
        {
            const string sql = @"
                SELECT id, nome, documento, genero, rg, estado_civil, nasc, cep,
                       endereco, numero, bairro, cidade, estado, celular, email, obs, situacao
                FROM clientes
                WHERE id = @id
                LIMIT 1;
            ";

            try
            {
                using (MySqlConnection cn = new MySqlConnection(strCon))
                {
                    cn.Open();
                    using (MySqlCommand cmd = cn.CreateCommand())
                    {
                        cmd.CommandText = sql;
                        cmd.Parameters.AddWithValue("@id", id);

                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                            {
                                Funcoes.MsgWarning("Cliente não encontrado.");
                                return;
                            }

                            if (!string.IsNullOrEmpty(TxtId.Text))
                                BtSalvar.Text = "Atualizar";

                            // Nome
                            TxtNomeCliente.Text = dr["nome"] != DBNull.Value ? dr["nome"].ToString() : string.Empty;

                            if (dr["documento"].ToString().Length == 11)
                            {
                                OpCPF.Checked = true;
                            }
                            else
                            {
                                OpCnpj.Checked = true;
                            }

                            // Documento
                            TxtDocumento.Text = dr["documento"] != DBNull.Value ? dr["documento"].ToString() : string.Empty;

                            // Gênero
                            var genero = dr["genero"] != DBNull.Value ? dr["genero"].ToString() : string.Empty;
                            OpM.Checked = genero == "Masculino";
                            OpF.Checked = genero == "Feminino";
                            OpO.Checked = genero == "Outros";

                            // RG
                            TxtRg.Text = dr["rg"] != DBNull.Value ? dr["rg"].ToString() : string.Empty;

                            // Estado civil
                            CbEstadoCivil.Text = dr["estado_civil"] != DBNull.Value ? dr["estado_civil"].ToString() : string.Empty;

                            // Data de nascimento
                            if (dr["nasc"] != DBNull.Value)
                            {
                                try
                                {
                                    DateTime nasc = Convert.ToDateTime(dr["nasc"]);
                                    DataNasc.Text = nasc.ToString("dd/MM/yyyy");
                                }
                                catch
                                {
                                    DataNasc.Text = string.Empty;
                                }
                            }
                            else
                            {
                                DataNasc.Text = string.Empty;
                            }

                            // CEP / Endereço / Número / Bairro / Cidade / Estado
                            CEP.Text = dr["cep"] != DBNull.Value ? dr["cep"].ToString() : string.Empty;
                            TxtEndereco.Text = dr["endereco"] != DBNull.Value ? dr["endereco"].ToString() : string.Empty;
                            TxtNumEndereco.Text = dr["numero"] != DBNull.Value ? dr["numero"].ToString() : string.Empty;
                            CbBairro.Text = dr["bairro"] != DBNull.Value ? dr["bairro"].ToString() : string.Empty;
                            CbCidade.Text = dr["cidade"] != DBNull.Value ? dr["cidade"].ToString() : string.Empty;
                            CbEstado.Text = dr["estado"] != DBNull.Value ? dr["estado"].ToString() : string.Empty;

                            // Contato / Email / Obs
                            TxtCelular.Text = dr["celular"] != DBNull.Value ? dr["celular"].ToString() : string.Empty;
                            TxtEmail.Text = dr["email"] != DBNull.Value ? dr["email"].ToString() : string.Empty;
                            TxtIbs.Text = dr["obs"] != DBNull.Value ? dr["obs"].ToString() : string.Empty;

                            // Situação (string "Ativo" / "Inativo")
                            if (dr["situacao"] != DBNull.Value)
                            {
                                var situacaoStr = dr["situacao"].ToString();
                                FlAtivo.Checked = string.Equals(situacaoStr?.Trim(), "Ativo", System.StringComparison.OrdinalIgnoreCase);
                            }
                            else
                            {
                                FlAtivo.Checked = false;
                            }

                            if (File.Exists(pastaFotos + "/Fotos/" + TxtId.Text + ".png"))
                            {
                                pictureBox1.Image = Image.FromFile(pastaFotos + "/Fotos/" + TxtId.Text + ".png");
                            }
                            else
                            {
                                pictureBox1.Image = Properties.Resources.avatar_1577909_640;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CEP_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (CEP.Text.Replace(" ", "").Length == 0)
                return;

            if(CEP.Text.Replace(" ", "").Length < 8)
            {
                Funcoes.MsgWarning("Informação incompleta");
                e.Cancel = true;
                return;
            }



            using (HttpClient client = new HttpClient()) 
            {
                try
                {
                    LblConCep.Visible = true;
                    Application.DoEvents();
                    HttpResponseMessage response = client.GetAsync($"https://viacep.com.br/ws/{CEP.Text.Replace("-", "")}/json/").Result;

                    dynamic json = JsonConvert.DeserializeObject(response.Content.ReadAsStringAsync().Result);

                    if (json.erro == null)
                    {
                        TxtEndereco.Text = json.logradouro.ToString();
                        CbBairro.Text = json.bairro.ToString();
                        CbCidade.Text = json.localidade.ToString();
                        CbEstado.Text = json.uf.ToString();

                        foreach (var item in CbEstado.Items)
                        {
                            if (item.ToString().Contains($"({CbEstado.Text})"))
                            {
                                CbEstado.Text = item.ToString();
                                break;
                            }
                        }
                    }
                    else
                    {
                        Funcoes.MsgErro("CEP não localizado ...");
                        TxtEndereco.Text = string.Empty;
                        CbBairro.Text = string.Empty;
                        CbCidade.Text = string.Empty;
                        CbEstado.Text = string.Empty;
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Ocorreu um erro");
                }
            }

            LblConCep.Visible = false;
        }
    }
}
