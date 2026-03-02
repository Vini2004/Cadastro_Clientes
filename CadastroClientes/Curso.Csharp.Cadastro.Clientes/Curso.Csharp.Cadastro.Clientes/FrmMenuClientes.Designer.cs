namespace Curso.Csharp.Cadastro.Clientes
{
    partial class FrmMenuClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuClientes));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            colorDialog1 = new ColorDialog();
            groupBox1 = new GroupBox();
            BtFicha = new Button();
            BtRelatorio = new Button();
            BtEdit = new Button();
            BtAdd = new Button();
            GridClientes = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            foto = new DataGridViewImageColumn();
            nome = new DataGridViewTextBoxColumn();
            documento = new DataGridViewTextBoxColumn();
            genero = new DataGridViewTextBoxColumn();
            rg = new DataGridViewTextBoxColumn();
            estado_civil = new DataGridViewTextBoxColumn();
            nasc = new DataGridViewTextBoxColumn();
            cep = new DataGridViewTextBoxColumn();
            endereco = new DataGridViewTextBoxColumn();
            numero = new DataGridViewTextBoxColumn();
            bairro = new DataGridViewTextBoxColumn();
            cidade = new DataGridViewTextBoxColumn();
            estado = new DataGridViewTextBoxColumn();
            celular = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            obs = new DataGridViewTextBoxColumn();
            situacao = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            PesqTodos = new RadioButton();
            PesqAtivo = new RadioButton();
            PesqCancelado = new RadioButton();
            PesqDataNasc = new MaskedTextBox();
            label6 = new Label();
            PesqEnd = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label2 = new Label();
            PesqEstCivil = new ComboBox();
            PesqGenero = new ComboBox();
            PesqNomeCpfCnpj = new TextBox();
            label1 = new Label();
            PesqCod = new TextBox();
            label3 = new Label();
            LblTotalLocalizado = new Label();
            LblTotalAtivos = new Label();
            LblTotalInativos = new Label();
            LblNadaEncontrado = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)GridClientes).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(BtFicha);
            groupBox1.Controls.Add(BtRelatorio);
            groupBox1.Controls.Add(BtEdit);
            groupBox1.Controls.Add(BtAdd);
            groupBox1.Cursor = Cursors.Hand;
            groupBox1.ForeColor = Color.Silver;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(243, 88);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ações";
            // 
            // BtFicha
            // 
            BtFicha.BackColor = Color.Transparent;
            BtFicha.Enabled = false;
            BtFicha.FlatAppearance.BorderSize = 0;
            BtFicha.FlatStyle = FlatStyle.Flat;
            BtFicha.Image = (Image)resources.GetObject("BtFicha.Image");
            BtFicha.Location = new Point(178, 26);
            BtFicha.Name = "BtFicha";
            BtFicha.Size = new Size(48, 48);
            BtFicha.TabIndex = 1;
            BtFicha.UseVisualStyleBackColor = false;
            // 
            // BtRelatorio
            // 
            BtRelatorio.BackColor = Color.Transparent;
            BtRelatorio.FlatAppearance.BorderSize = 0;
            BtRelatorio.FlatStyle = FlatStyle.Flat;
            BtRelatorio.Image = (Image)resources.GetObject("BtRelatorio.Image");
            BtRelatorio.Location = new Point(124, 26);
            BtRelatorio.Name = "BtRelatorio";
            BtRelatorio.Size = new Size(48, 48);
            BtRelatorio.TabIndex = 1;
            BtRelatorio.UseVisualStyleBackColor = false;
            // 
            // BtEdit
            // 
            BtEdit.BackColor = Color.Transparent;
            BtEdit.Enabled = false;
            BtEdit.FlatAppearance.BorderSize = 0;
            BtEdit.FlatStyle = FlatStyle.Flat;
            BtEdit.Image = (Image)resources.GetObject("BtEdit.Image");
            BtEdit.Location = new Point(70, 26);
            BtEdit.Name = "BtEdit";
            BtEdit.Size = new Size(48, 48);
            BtEdit.TabIndex = 1;
            BtEdit.UseVisualStyleBackColor = false;
            BtEdit.Click += BtEdit_Click;
            // 
            // BtAdd
            // 
            BtAdd.BackColor = Color.Transparent;
            BtAdd.FlatAppearance.BorderSize = 0;
            BtAdd.FlatStyle = FlatStyle.Flat;
            BtAdd.Image = (Image)resources.GetObject("BtAdd.Image");
            BtAdd.Location = new Point(16, 26);
            BtAdd.Name = "BtAdd";
            BtAdd.Size = new Size(48, 48);
            BtAdd.TabIndex = 1;
            BtAdd.UseVisualStyleBackColor = false;
            BtAdd.Click += BtAdd_Click;
            // 
            // GridClientes
            // 
            GridClientes.AllowUserToAddRows = false;
            GridClientes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.AliceBlue;
            GridClientes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            GridClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            GridClientes.BackgroundColor = Color.White;
            GridClientes.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.ActiveCaption;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            GridClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            GridClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            GridClientes.Columns.AddRange(new DataGridViewColumn[] { id, foto, nome, documento, genero, rg, estado_civil, nasc, cep, endereco, numero, bairro, cidade, estado, celular, email, obs, situacao });
            GridClientes.EnableHeadersVisualStyles = false;
            GridClientes.Location = new Point(15, 117);
            GridClientes.Name = "GridClientes";
            GridClientes.ReadOnly = true;
            GridClientes.RowHeadersWidth = 4;
            GridClientes.RowTemplate.Height = 30;
            GridClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            GridClientes.Size = new Size(1359, 492);
            GridClientes.TabIndex = 1;
            GridClientes.CellClick += GridClientes_CellClick;
            GridClientes.CellMouseEnter += GridClientes_CellMouseEnter;
            GridClientes.CellMouseLeave += GridClientes_CellMouseLeave;
            GridClientes.Sorted += GridClientes_Sorted;
            // 
            // id
            // 
            id.DataPropertyName = "id";
            dataGridViewCellStyle3.Padding = new Padding(3);
            id.DefaultCellStyle = dataGridViewCellStyle3;
            id.HeaderText = "Código";
            id.Name = "id";
            id.ReadOnly = true;
            id.Width = 83;
            // 
            // foto
            // 
            foto.HeaderText = "Foto";
            foto.Image = (Image)resources.GetObject("foto.Image");
            foto.ImageLayout = DataGridViewImageCellLayout.Zoom;
            foto.Name = "foto";
            foto.ReadOnly = true;
            foto.Width = 45;
            // 
            // nome
            // 
            nome.DataPropertyName = "nome";
            dataGridViewCellStyle4.Padding = new Padding(3);
            nome.DefaultCellStyle = dataGridViewCellStyle4;
            nome.HeaderText = "Nome";
            nome.Name = "nome";
            nome.ReadOnly = true;
            nome.Width = 75;
            // 
            // documento
            // 
            documento.DataPropertyName = "documento";
            documento.HeaderText = "CPF / CNPJ";
            documento.Name = "documento";
            documento.ReadOnly = true;
            documento.Width = 96;
            // 
            // genero
            // 
            genero.DataPropertyName = "genero";
            genero.HeaderText = "Gênero";
            genero.Name = "genero";
            genero.ReadOnly = true;
            genero.Width = 82;
            // 
            // rg
            // 
            rg.DataPropertyName = "rg";
            rg.HeaderText = "Rg";
            rg.Name = "rg";
            rg.ReadOnly = true;
            rg.Width = 52;
            // 
            // estado_civil
            // 
            estado_civil.DataPropertyName = "estado_civil";
            estado_civil.HeaderText = "Estado civil";
            estado_civil.Name = "estado_civil";
            estado_civil.ReadOnly = true;
            // 
            // nasc
            // 
            nasc.DataPropertyName = "nasc";
            nasc.HeaderText = "Data nascimento";
            nasc.Name = "nasc";
            nasc.ReadOnly = true;
            nasc.Width = 133;
            // 
            // cep
            // 
            cep.DataPropertyName = "cep";
            cep.HeaderText = "Cep";
            cep.Name = "cep";
            cep.ReadOnly = true;
            cep.Width = 60;
            // 
            // endereco
            // 
            endereco.DataPropertyName = "endereco";
            endereco.HeaderText = "Endereço";
            endereco.Name = "endereco";
            endereco.ReadOnly = true;
            endereco.Width = 96;
            // 
            // numero
            // 
            numero.DataPropertyName = "numero";
            numero.HeaderText = "Numero";
            numero.Name = "numero";
            numero.ReadOnly = true;
            numero.Width = 88;
            // 
            // bairro
            // 
            bairro.DataPropertyName = "bairro";
            bairro.HeaderText = "Bairro";
            bairro.Name = "bairro";
            bairro.ReadOnly = true;
            bairro.Width = 74;
            // 
            // cidade
            // 
            cidade.DataPropertyName = "cidade";
            cidade.HeaderText = "Cidade";
            cidade.Name = "cidade";
            cidade.ReadOnly = true;
            cidade.Width = 81;
            // 
            // estado
            // 
            estado.DataPropertyName = "estado";
            estado.HeaderText = "Estado";
            estado.Name = "estado";
            estado.ReadOnly = true;
            estado.Width = 79;
            // 
            // celular
            // 
            celular.DataPropertyName = "celular";
            celular.HeaderText = "Celular";
            celular.Name = "celular";
            celular.ReadOnly = true;
            celular.Width = 80;
            // 
            // email
            // 
            email.DataPropertyName = "email";
            email.HeaderText = "Email";
            email.Name = "email";
            email.ReadOnly = true;
            email.Width = 71;
            // 
            // obs
            // 
            obs.DataPropertyName = "obs";
            obs.HeaderText = "Observação";
            obs.Name = "obs";
            obs.ReadOnly = true;
            obs.Width = 112;
            // 
            // situacao
            // 
            situacao.DataPropertyName = "situacao";
            situacao.HeaderText = "Situação";
            situacao.Name = "situacao";
            situacao.ReadOnly = true;
            situacao.Width = 91;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(PesqTodos);
            groupBox2.Controls.Add(PesqAtivo);
            groupBox2.Controls.Add(PesqCancelado);
            groupBox2.Controls.Add(PesqDataNasc);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(PesqEnd);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(PesqEstCivil);
            groupBox2.Controls.Add(PesqGenero);
            groupBox2.Controls.Add(PesqNomeCpfCnpj);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(PesqCod);
            groupBox2.Controls.Add(label3);
            groupBox2.Cursor = Cursors.Hand;
            groupBox2.ForeColor = Color.Silver;
            groupBox2.Location = new Point(261, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1113, 88);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Filtros";
            // 
            // PesqTodos
            // 
            PesqTodos.AutoSize = true;
            PesqTodos.BackColor = Color.Transparent;
            PesqTodos.Checked = true;
            PesqTodos.Location = new Point(987, 8);
            PesqTodos.Name = "PesqTodos";
            PesqTodos.Size = new Size(67, 24);
            PesqTodos.TabIndex = 18;
            PesqTodos.TabStop = true;
            PesqTodos.Text = "Todos";
            PesqTodos.TextImageRelation = TextImageRelation.ImageBeforeText;
            PesqTodos.UseVisualStyleBackColor = false;
            PesqTodos.CheckedChanged += PesqSituacao_CheckedChanged;
            // 
            // PesqAtivo
            // 
            PesqAtivo.AutoSize = true;
            PesqAtivo.BackColor = Color.Transparent;
            PesqAtivo.ForeColor = Color.FromArgb(0, 192, 0);
            PesqAtivo.Location = new Point(987, 34);
            PesqAtivo.Name = "PesqAtivo";
            PesqAtivo.Size = new Size(62, 24);
            PesqAtivo.TabIndex = 20;
            PesqAtivo.Text = "Ativo";
            PesqAtivo.UseVisualStyleBackColor = false;
            PesqAtivo.CheckedChanged += PesqSituacao_CheckedChanged;
            // 
            // PesqCancelado
            // 
            PesqCancelado.AutoSize = true;
            PesqCancelado.BackColor = Color.Transparent;
            PesqCancelado.ForeColor = Color.Red;
            PesqCancelado.Location = new Point(987, 58);
            PesqCancelado.Name = "PesqCancelado";
            PesqCancelado.Size = new Size(72, 24);
            PesqCancelado.TabIndex = 19;
            PesqCancelado.Text = "Inativo";
            PesqCancelado.UseVisualStyleBackColor = false;
            PesqCancelado.CheckedChanged += PesqSituacao_CheckedChanged;
            // 
            // PesqDataNasc
            // 
            PesqDataNasc.Location = new Point(818, 44);
            PesqDataNasc.Mask = "00/00/0000";
            PesqDataNasc.Name = "PesqDataNasc";
            PesqDataNasc.Size = new Size(153, 27);
            PesqDataNasc.TabIndex = 17;
            PesqDataNasc.TextChanged += PesqDataNasc_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.ForeColor = Color.SteelBlue;
            label6.Location = new Point(818, 22);
            label6.Name = "label6";
            label6.Size = new Size(121, 20);
            label6.TabIndex = 16;
            label6.Text = "Data nascimento";
            // 
            // PesqEnd
            // 
            PesqEnd.ForeColor = Color.SteelBlue;
            PesqEnd.Location = new Point(607, 46);
            PesqEnd.Name = "PesqEnd";
            PesqEnd.Size = new Size(205, 27);
            PesqEnd.TabIndex = 13;
            PesqEnd.TextChanged += PesqCod_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.ForeColor = Color.SteelBlue;
            label5.Location = new Point(607, 22);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 14;
            label5.Text = "Endereço";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.ForeColor = Color.SteelBlue;
            label4.Location = new Point(456, 23);
            label4.Name = "label4";
            label4.Size = new Size(84, 20);
            label4.TabIndex = 12;
            label4.Text = "Estado civil";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.ForeColor = Color.SteelBlue;
            label2.Location = new Point(312, 22);
            label2.Name = "label2";
            label2.Size = new Size(57, 20);
            label2.TabIndex = 11;
            label2.Text = "Gênero";
            // 
            // PesqEstCivil
            // 
            PesqEstCivil.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            PesqEstCivil.AutoCompleteSource = AutoCompleteSource.ListItems;
            PesqEstCivil.DropDownHeight = 200;
            PesqEstCivil.DropDownStyle = ComboBoxStyle.DropDownList;
            PesqEstCivil.FormattingEnabled = true;
            PesqEstCivil.IntegralHeight = false;
            PesqEstCivil.Items.AddRange(new object[] { "Viúvo(a)", "Casado(a)", "Divorciado(a)", "Separado(a)", "Solteiro(a)" });
            PesqEstCivil.Location = new Point(459, 44);
            PesqEstCivil.Name = "PesqEstCivil";
            PesqEstCivil.Size = new Size(142, 28);
            PesqEstCivil.TabIndex = 10;
            PesqEstCivil.TextChanged += PesqCod_TextChanged;
            // 
            // PesqGenero
            // 
            PesqGenero.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            PesqGenero.AutoCompleteSource = AutoCompleteSource.ListItems;
            PesqGenero.DropDownHeight = 200;
            PesqGenero.DropDownStyle = ComboBoxStyle.DropDownList;
            PesqGenero.FormattingEnabled = true;
            PesqGenero.IntegralHeight = false;
            PesqGenero.Items.AddRange(new object[] { "Masculino", "Feminino", "Outros" });
            PesqGenero.Location = new Point(312, 45);
            PesqGenero.Name = "PesqGenero";
            PesqGenero.Size = new Size(141, 28);
            PesqGenero.TabIndex = 9;
            PesqGenero.TextChanged += PesqCod_TextChanged;
            // 
            // PesqNomeCpfCnpj
            // 
            PesqNomeCpfCnpj.ForeColor = Color.SteelBlue;
            PesqNomeCpfCnpj.Location = new Point(101, 46);
            PesqNomeCpfCnpj.Name = "PesqNomeCpfCnpj";
            PesqNomeCpfCnpj.Size = new Size(205, 27);
            PesqNomeCpfCnpj.TabIndex = 7;
            PesqNomeCpfCnpj.TextChanged += PesqNomeCpfCnpj_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(101, 23);
            label1.Name = "label1";
            label1.Size = new Size(141, 20);
            label1.TabIndex = 8;
            label1.Text = "Nome/ CPF ou CNPJ";
            // 
            // PesqCod
            // 
            PesqCod.ForeColor = Color.SteelBlue;
            PesqCod.Location = new Point(6, 46);
            PesqCod.Name = "PesqCod";
            PesqCod.Size = new Size(87, 27);
            PesqCod.TabIndex = 5;
            PesqCod.TextChanged += PesqCod_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.ForeColor = Color.SteelBlue;
            label3.Location = new Point(20, 23);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 6;
            label3.Text = "Código";
            // 
            // LblTotalLocalizado
            // 
            LblTotalLocalizado.AutoSize = true;
            LblTotalLocalizado.Font = new Font("Segoe UI", 11F);
            LblTotalLocalizado.ForeColor = Color.SteelBlue;
            LblTotalLocalizado.Location = new Point(28, 630);
            LblTotalLocalizado.Name = "LblTotalLocalizado";
            LblTotalLocalizado.Size = new Size(115, 20);
            LblTotalLocalizado.TabIndex = 21;
            LblTotalLocalizado.Text = "Total localizado";
            // 
            // LblTotalAtivos
            // 
            LblTotalAtivos.AutoSize = true;
            LblTotalAtivos.Font = new Font("Segoe UI", 11F);
            LblTotalAtivos.ForeColor = Color.FromArgb(0, 192, 0);
            LblTotalAtivos.Location = new Point(573, 630);
            LblTotalAtivos.Name = "LblTotalAtivos";
            LblTotalAtivos.Size = new Size(115, 20);
            LblTotalAtivos.TabIndex = 22;
            LblTotalAtivos.Text = "Total localizado";
            // 
            // LblTotalInativos
            // 
            LblTotalInativos.AutoSize = true;
            LblTotalInativos.Font = new Font("Segoe UI", 11F);
            LblTotalInativos.ForeColor = Color.Red;
            LblTotalInativos.Location = new Point(1006, 630);
            LblTotalInativos.Name = "LblTotalInativos";
            LblTotalInativos.Size = new Size(115, 20);
            LblTotalInativos.TabIndex = 23;
            LblTotalInativos.Text = "Total localizado";
            // 
            // LblNadaEncontrado
            // 
            LblNadaEncontrado.BackColor = Color.White;
            LblNadaEncontrado.Font = new Font("Rockwell Extra Bold", 25F);
            LblNadaEncontrado.ForeColor = Color.Red;
            LblNadaEncontrado.Image = (Image)resources.GetObject("LblNadaEncontrado.Image");
            LblNadaEncontrado.ImageAlign = ContentAlignment.MiddleLeft;
            LblNadaEncontrado.Location = new Point(15, 166);
            LblNadaEncontrado.Name = "LblNadaEncontrado";
            LblNadaEncontrado.Padding = new Padding(140, 0, 0, 0);
            LblNadaEncontrado.Size = new Size(1359, 443);
            LblNadaEncontrado.TabIndex = 24;
            LblNadaEncontrado.Text = "Nada encontrado...";
            LblNadaEncontrado.TextAlign = ContentAlignment.MiddleCenter;
            LblNadaEncontrado.Visible = false;
            // 
            // FrmMenuClientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1390, 681);
            Controls.Add(LblNadaEncontrado);
            Controls.Add(LblTotalInativos);
            Controls.Add(LblTotalAtivos);
            Controls.Add(LblTotalLocalizado);
            Controls.Add(GridClientes);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 11F);
            ForeColor = Color.SteelBlue;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmMenuClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu clientes";
            Load += FrmMenuClientes_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)GridClientes).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ColorDialog colorDialog1;
        private GroupBox groupBox1;
        private Button BtFicha;
        private Button BtRelatorio;
        private Button BtEdit;
        private Button BtAdd;
        private DataGridView GridClientes;
        private GroupBox groupBox2;
        private TextBox PesqCod;
        private Label label3;
        private TextBox PesqNomeCpfCnpj;
        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
        private ComboBox CbEstadoCivil;
        private Label label4;
        private ComboBox PesqEstCivil;
        private ComboBox PesqGenero;
        private TextBox PesqEnd;
        private Label label5;
        private Label label6;
        private MaskedTextBox PesqDataNasc;
        private RadioButton PesqTodos;
        private RadioButton PesqAtivo;
        private RadioButton PesqCancelado;
        private Label LblTotalLocalizado;
        private Label label7;
        private Label LblTotalInativos;
        private Label LblTotalAtivos;
        private DataGridViewTextBoxColumn id;
        private DataGridViewImageColumn foto;
        private DataGridViewTextBoxColumn nome;
        private DataGridViewTextBoxColumn documento;
        private DataGridViewTextBoxColumn genero;
        private DataGridViewTextBoxColumn rg;
        private DataGridViewTextBoxColumn estado_civil;
        private DataGridViewTextBoxColumn nasc;
        private DataGridViewTextBoxColumn cep;
        private DataGridViewTextBoxColumn endereco;
        private DataGridViewTextBoxColumn numero;
        private DataGridViewTextBoxColumn bairro;
        private DataGridViewTextBoxColumn cidade;
        private DataGridViewTextBoxColumn estado;
        private DataGridViewTextBoxColumn celular;
        private DataGridViewTextBoxColumn email;
        private DataGridViewTextBoxColumn obs;
        private DataGridViewTextBoxColumn situacao;
        private Label LblNadaEncontrado;
    }
}