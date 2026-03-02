namespace Curso.Csharp.Cadastro.Clientes
{
    partial class FrmCadCliente
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadCliente));
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            TxtId = new TextBox();
            TxtNomeCliente = new TextBox();
            TxtRg = new TextBox();
            TxtNumEndereco = new TextBox();
            TxtEmail = new TextBox();
            label15 = new Label();
            label16 = new Label();
            TxtIbs = new TextBox();
            OpM = new RadioButton();
            OpF = new RadioButton();
            OpO = new RadioButton();
            FlAtivo = new CheckBox();
            TxtDocumento = new MaskedTextBox();
            DataNasc = new MaskedTextBox();
            CEP = new MaskedTextBox();
            TxtCelular = new MaskedTextBox();
            panel1 = new Panel();
            label2 = new Label();
            CbEstado = new ComboBox();
            CbEstadoCivil = new ComboBox();
            TxtEndereco = new ComboBox();
            CbBairro = new ComboBox();
            CbCidade = new ComboBox();
            pictureBox1 = new PictureBox();
            BtRemoverFoto = new Button();
            BtFechar = new Button();
            BtNovo = new Button();
            BtSalvar = new Button();
            label18 = new Label();
            label17 = new Label();
            label19 = new Label();
            label20 = new Label();
            BtAddFoto = new Button();
            OpCPF = new RadioButton();
            panel2 = new Panel();
            OpCnpj = new RadioButton();
            button1 = new Button();
            LblConCep = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 62;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(284, 25);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 4;
            label3.Text = "Nome do cliente";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(311, 89);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 4;
            label4.Text = "Genero";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(158, 151);
            label5.Name = "label5";
            label5.Size = new Size(28, 20);
            label5.TabIndex = 8;
            label5.Text = "RG";
            // 
            // label6
            // 
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(100, 23);
            label6.TabIndex = 61;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F);
            label7.Location = new Point(313, 151);
            label7.Name = "label7";
            label7.Size = new Size(84, 20);
            label7.TabIndex = 10;
            label7.Text = "Estado civil";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F);
            label8.Location = new Point(3, 284);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 11;
            label8.Text = "Bairro";
            // 
            // label9
            // 
            label9.Location = new Point(0, 0);
            label9.Name = "label9";
            label9.Size = new Size(100, 23);
            label9.TabIndex = 60;
            // 
            // label10
            // 
            label10.Location = new Point(0, 0);
            label10.Name = "label10";
            label10.Size = new Size(100, 23);
            label10.TabIndex = 59;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F);
            label11.Location = new Point(390, 352);
            label11.Name = "label11";
            label11.Size = new Size(52, 20);
            label11.TabIndex = 14;
            label11.Text = "E-mail";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(224, 353);
            label12.Name = "label12";
            label12.Size = new Size(55, 20);
            label12.TabIndex = 15;
            label12.Text = "Celular";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11F);
            label13.Location = new Point(572, 221);
            label13.Name = "label13";
            label13.Size = new Size(26, 20);
            label13.TabIndex = 16;
            label13.Text = "Nº";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 11F);
            label14.Location = new Point(566, 151);
            label14.Name = "label14";
            label14.Size = new Size(121, 20);
            label14.TabIndex = 17;
            label14.Text = "Data nascimento";
            // 
            // TxtId
            // 
            TxtId.Location = new Point(158, 48);
            TxtId.Name = "TxtId";
            TxtId.ReadOnly = true;
            TxtId.Size = new Size(120, 27);
            TxtId.TabIndex = 18;
            TxtId.TabStop = false;
            TxtId.TextAlign = HorizontalAlignment.Center;
            // 
            // TxtNomeCliente
            // 
            TxtNomeCliente.Location = new Point(284, 48);
            TxtNomeCliente.Name = "TxtNomeCliente";
            TxtNomeCliente.Size = new Size(435, 27);
            TxtNomeCliente.TabIndex = 0;
            // 
            // TxtRg
            // 
            TxtRg.Location = new Point(158, 174);
            TxtRg.Name = "TxtRg";
            TxtRg.Size = new Size(149, 27);
            TxtRg.TabIndex = 5;
            // 
            // TxtNumEndereco
            // 
            TxtNumEndereco.Location = new Point(572, 244);
            TxtNumEndereco.Name = "TxtNumEndereco";
            TxtNumEndereco.Size = new Size(147, 27);
            TxtNumEndereco.TabIndex = 10;
            // 
            // TxtEmail
            // 
            TxtEmail.Location = new Point(390, 376);
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(329, 27);
            TxtEmail.TabIndex = 15;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 11F);
            label15.Location = new Point(10, 531);
            label15.Name = "label15";
            label15.Size = new Size(130, 20);
            label15.TabIndex = 30;
            label15.Text = "Situação cadastral";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 11F);
            label16.Location = new Point(3, 425);
            label16.Name = "label16";
            label16.Size = new Size(93, 20);
            label16.TabIndex = 31;
            label16.Text = "Observações";
            // 
            // TxtIbs
            // 
            TxtIbs.Location = new Point(9, 448);
            TxtIbs.Multiline = true;
            TxtIbs.Name = "TxtIbs";
            TxtIbs.Size = new Size(710, 69);
            TxtIbs.TabIndex = 16;
            // 
            // OpM
            // 
            OpM.AutoSize = true;
            OpM.BackColor = Color.Transparent;
            OpM.Location = new Point(3, 3);
            OpM.Name = "OpM";
            OpM.Size = new Size(94, 24);
            OpM.TabIndex = 0;
            OpM.TabStop = true;
            OpM.Text = "Masculino";
            OpM.TextImageRelation = TextImageRelation.ImageBeforeText;
            OpM.UseVisualStyleBackColor = false;
            // 
            // OpF
            // 
            OpF.AutoSize = true;
            OpF.BackColor = Color.Transparent;
            OpF.Location = new Point(101, 3);
            OpF.Name = "OpF";
            OpF.Size = new Size(88, 24);
            OpF.TabIndex = 2;
            OpF.Text = "Feminino";
            OpF.UseVisualStyleBackColor = false;
            // 
            // OpO
            // 
            OpO.AutoSize = true;
            OpO.BackColor = Color.Transparent;
            OpO.Location = new Point(195, 3);
            OpO.Name = "OpO";
            OpO.Size = new Size(71, 24);
            OpO.TabIndex = 0;
            OpO.TabStop = true;
            OpO.Text = "Outros";
            OpO.UseVisualStyleBackColor = false;
            // 
            // FlAtivo
            // 
            FlAtivo.AutoSize = true;
            FlAtivo.BackColor = Color.Transparent;
            FlAtivo.Checked = true;
            FlAtivo.CheckState = CheckState.Checked;
            FlAtivo.Location = new Point(146, 531);
            FlAtivo.Name = "FlAtivo";
            FlAtivo.Size = new Size(63, 24);
            FlAtivo.TabIndex = 42;
            FlAtivo.TabStop = false;
            FlAtivo.Text = "Ativo";
            FlAtivo.UseVisualStyleBackColor = false;
            // 
            // TxtDocumento
            // 
            TxtDocumento.BeepOnError = true;
            TxtDocumento.Location = new Point(158, 111);
            TxtDocumento.Mask = "000,000,000-00";
            TxtDocumento.Name = "TxtDocumento";
            TxtDocumento.Size = new Size(153, 27);
            TxtDocumento.TabIndex = 3;
            TxtDocumento.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            // 
            // DataNasc
            // 
            DataNasc.Location = new Point(566, 174);
            DataNasc.Mask = "00/00/0000";
            DataNasc.Name = "DataNasc";
            DataNasc.Size = new Size(153, 27);
            DataNasc.TabIndex = 7;
            DataNasc.Validating += DataNasc_Validating;
            // 
            // CEP
            // 
            CEP.Location = new Point(9, 244);
            CEP.Mask = "00000-000";
            CEP.Name = "CEP";
            CEP.Size = new Size(177, 27);
            CEP.TabIndex = 8;
            CEP.Validating += CEP_Validating;
            // 
            // TxtCelular
            // 
            TxtCelular.Location = new Point(224, 376);
            TxtCelular.Mask = "(00) 00000-0000";
            TxtCelular.Name = "TxtCelular";
            TxtCelular.Size = new Size(160, 27);
            TxtCelular.TabIndex = 14;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(OpM);
            panel1.Controls.Add(OpF);
            panel1.Controls.Add(OpO);
            panel1.Location = new Point(313, 106);
            panel1.Name = "panel1";
            panel1.Size = new Size(285, 32);
            panel1.TabIndex = 47;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(3, 352);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 49;
            label2.Text = "Estado";
            // 
            // CbEstado
            // 
            CbEstado.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CbEstado.AutoCompleteSource = AutoCompleteSource.ListItems;
            CbEstado.DropDownHeight = 200;
            CbEstado.FormattingEnabled = true;
            CbEstado.IntegralHeight = false;
            CbEstado.Items.AddRange(new object[] { "Acre (AC)", "Alagoas (AL)", "Amapá (AP)", "Amazonas (AM)", "Bahia (BA)", "Ceará (CE)", "Distrito Federal (DF)", "Espírito Santo (ES)", "Goiás (GO)", "Maranhão (MA)", "Mato Grosso (MT)", "Mato Grosso do Sul (MS)", "Minas Gerais (MG)", "Pará (PA)", "Paraíba (PB)", "Paraná (PR)", "Pernambuco (PE)", "Piauí (PI)", "Rio de Janeiro (RJ)", "Rio Grande do Norte (RN)", "Rio Grande do Sul (RS)", "Rondônia (RO)", "Roraima (RR)", "Santa Catarina (SC)", "São Paulo (SP)", "Sergipe (SE)", "Tocantins (TO)" });
            CbEstado.Location = new Point(9, 375);
            CbEstado.Name = "CbEstado";
            CbEstado.Size = new Size(209, 28);
            CbEstado.TabIndex = 13;
            // 
            // CbEstadoCivil
            // 
            CbEstadoCivil.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CbEstadoCivil.AutoCompleteSource = AutoCompleteSource.ListItems;
            CbEstadoCivil.DropDownHeight = 200;
            CbEstadoCivil.DropDownStyle = ComboBoxStyle.DropDownList;
            CbEstadoCivil.FormattingEnabled = true;
            CbEstadoCivil.IntegralHeight = false;
            CbEstadoCivil.Items.AddRange(new object[] { "Viúvo(a)", "Casado(a)", "Divorciado(a)", "Separado(a)", "Solteiro(a)" });
            CbEstadoCivil.Location = new Point(316, 174);
            CbEstadoCivil.Name = "CbEstadoCivil";
            CbEstadoCivil.Size = new Size(244, 28);
            CbEstadoCivil.TabIndex = 6;
            // 
            // TxtEndereco
            // 
            TxtEndereco.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            TxtEndereco.AutoCompleteSource = AutoCompleteSource.ListItems;
            TxtEndereco.DisplayMember = "endereco";
            TxtEndereco.DropDownHeight = 200;
            TxtEndereco.FormattingEnabled = true;
            TxtEndereco.IntegralHeight = false;
            TxtEndereco.Items.AddRange(new object[] { "Viúvo(a)", "Casado(a)", "Divorciado(a)", "Separado(a)", "Solteiro(a)" });
            TxtEndereco.Location = new Point(192, 244);
            TxtEndereco.Name = "TxtEndereco";
            TxtEndereco.Size = new Size(374, 28);
            TxtEndereco.TabIndex = 9;
            // 
            // CbBairro
            // 
            CbBairro.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CbBairro.AutoCompleteSource = AutoCompleteSource.ListItems;
            CbBairro.DropDownHeight = 200;
            CbBairro.FormattingEnabled = true;
            CbBairro.IntegralHeight = false;
            CbBairro.Items.AddRange(new object[] { "Viúvo(a)", "Casado(a)", "Divorciado(a)", "Separado(a)", "Solteiro(a)" });
            CbBairro.Location = new Point(9, 307);
            CbBairro.Name = "CbBairro";
            CbBairro.Size = new Size(307, 28);
            CbBairro.TabIndex = 11;
            // 
            // CbCidade
            // 
            CbCidade.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            CbCidade.AutoCompleteSource = AutoCompleteSource.ListItems;
            CbCidade.DropDownHeight = 200;
            CbCidade.FormattingEnabled = true;
            CbCidade.IntegralHeight = false;
            CbCidade.Items.AddRange(new object[] { "Viúvo(a)", "Casado(a)", "Divorciado(a)", "Separado(a)", "Solteiro(a)" });
            CbCidade.Location = new Point(322, 307);
            CbCidade.Name = "CbCidade";
            CbCidade.Size = new Size(397, 28);
            CbCidade.TabIndex = 12;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = Properties.Resources.avatar_1577909_640;
            pictureBox1.Location = new Point(9, 17);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 154);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 55;
            pictureBox1.TabStop = false;
            // 
            // BtRemoverFoto
            // 
            BtRemoverFoto.BackColor = Color.Gray;
            BtRemoverFoto.Cursor = Cursors.Hand;
            BtRemoverFoto.FlatAppearance.BorderSize = 0;
            BtRemoverFoto.FlatStyle = FlatStyle.Flat;
            BtRemoverFoto.ForeColor = Color.White;
            BtRemoverFoto.Image = (Image)resources.GetObject("BtRemoverFoto.Image");
            BtRemoverFoto.Location = new Point(109, 177);
            BtRemoverFoto.Name = "BtRemoverFoto";
            BtRemoverFoto.Size = new Size(39, 32);
            BtRemoverFoto.TabIndex = 57;
            BtRemoverFoto.TabStop = false;
            BtRemoverFoto.TextAlign = ContentAlignment.TopCenter;
            BtRemoverFoto.UseVisualStyleBackColor = false;
            BtRemoverFoto.Click += BtRemoverFoto_Click;
            // 
            // BtFechar
            // 
            BtFechar.BackColor = Color.Gray;
            BtFechar.Cursor = Cursors.Hand;
            BtFechar.FlatAppearance.BorderSize = 0;
            BtFechar.FlatStyle = FlatStyle.Flat;
            BtFechar.ForeColor = Color.White;
            BtFechar.Location = new Point(10, 593);
            BtFechar.Name = "BtFechar";
            BtFechar.Size = new Size(94, 32);
            BtFechar.TabIndex = 17;
            BtFechar.TabStop = false;
            BtFechar.Text = "Fechar";
            BtFechar.TextAlign = ContentAlignment.TopCenter;
            BtFechar.UseVisualStyleBackColor = false;
            BtFechar.Click += BtFechar_Click;
            // 
            // BtNovo
            // 
            BtNovo.BackColor = Color.LightSeaGreen;
            BtNovo.Cursor = Cursors.Hand;
            BtNovo.FlatAppearance.BorderSize = 0;
            BtNovo.FlatStyle = FlatStyle.Flat;
            BtNovo.ForeColor = Color.White;
            BtNovo.Location = new Point(115, 593);
            BtNovo.Name = "BtNovo";
            BtNovo.Size = new Size(94, 32);
            BtNovo.TabIndex = 18;
            BtNovo.TabStop = false;
            BtNovo.Text = "Novo";
            BtNovo.TextAlign = ContentAlignment.TopCenter;
            BtNovo.UseVisualStyleBackColor = false;
            BtNovo.Click += BtNovo_Click;
            // 
            // BtSalvar
            // 
            BtSalvar.BackColor = Color.Green;
            BtSalvar.Cursor = Cursors.Hand;
            BtSalvar.FlatAppearance.BorderSize = 0;
            BtSalvar.FlatStyle = FlatStyle.Flat;
            BtSalvar.ForeColor = Color.White;
            BtSalvar.Location = new Point(625, 593);
            BtSalvar.Name = "BtSalvar";
            BtSalvar.Size = new Size(94, 32);
            BtSalvar.TabIndex = 19;
            BtSalvar.Text = "Salvar";
            BtSalvar.TextAlign = ContentAlignment.TopCenter;
            BtSalvar.UseVisualStyleBackColor = false;
            BtSalvar.Click += BtSalvar_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(9, 221);
            label18.Name = "label18";
            label18.Size = new Size(34, 20);
            label18.TabIndex = 64;
            label18.Text = "CEP";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(192, 221);
            label17.Name = "label17";
            label17.Size = new Size(71, 20);
            label17.TabIndex = 65;
            label17.Text = "Endereço";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(322, 284);
            label19.Name = "label19";
            label19.Size = new Size(56, 20);
            label19.TabIndex = 66;
            label19.Text = "Cidade";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(158, 25);
            label20.Name = "label20";
            label20.Size = new Size(58, 20);
            label20.TabIndex = 67;
            label20.Text = "Código";
            // 
            // BtAddFoto
            // 
            BtAddFoto.Location = new Point(9, 174);
            BtAddFoto.Name = "BtAddFoto";
            BtAddFoto.Size = new Size(95, 35);
            BtAddFoto.TabIndex = 69;
            BtAddFoto.Text = "Imagem";
            BtAddFoto.UseVisualStyleBackColor = true;
            BtAddFoto.Click += BtAddFoto_Click;
            // 
            // OpCPF
            // 
            OpCPF.AutoSize = true;
            OpCPF.BackColor = Color.Transparent;
            OpCPF.Checked = true;
            OpCPF.Location = new Point(4, 5);
            OpCPF.Name = "OpCPF";
            OpCPF.Size = new Size(51, 24);
            OpCPF.TabIndex = 0;
            OpCPF.TabStop = true;
            OpCPF.Text = "CPF";
            OpCPF.TextImageRelation = TextImageRelation.ImageBeforeText;
            OpCPF.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(OpCnpj);
            panel2.Controls.Add(OpCPF);
            panel2.Location = new Point(154, 76);
            panel2.Name = "panel2";
            panel2.Size = new Size(124, 33);
            panel2.TabIndex = 1;
            // 
            // OpCnpj
            // 
            OpCnpj.AutoSize = true;
            OpCnpj.BackColor = Color.Transparent;
            OpCnpj.Location = new Point(61, 6);
            OpCnpj.Name = "OpCnpj";
            OpCnpj.Size = new Size(59, 24);
            OpCnpj.TabIndex = 1;
            OpCnpj.Text = "CNPJ";
            OpCnpj.TextImageRelation = TextImageRelation.ImageBeforeText;
            OpCnpj.UseVisualStyleBackColor = false;
            OpCnpj.CheckedChanged += OpCnpj_CheckedChanged;
            // 
            // button1
            // 
            button1.Location = new Point(321, 567);
            button1.Name = "button1";
            button1.Size = new Size(121, 43);
            button1.TabIndex = 70;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // LblConCep
            // 
            LblConCep.AutoSize = true;
            LblConCep.ForeColor = Color.SlateGray;
            LblConCep.Location = new Point(82, 274);
            LblConCep.Name = "LblConCep";
            LblConCep.Size = new Size(101, 20);
            LblConCep.TabIndex = 67;
            LblConCep.Text = "Consultando...";
            LblConCep.Visible = false;
            // 
            // FrmCadCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(789, 651);
            Controls.Add(button1);
            Controls.Add(BtAddFoto);
            Controls.Add(LblConCep);
            Controls.Add(label20);
            Controls.Add(label19);
            Controls.Add(label17);
            Controls.Add(label18);
            Controls.Add(BtSalvar);
            Controls.Add(BtNovo);
            Controls.Add(BtFechar);
            Controls.Add(BtRemoverFoto);
            Controls.Add(pictureBox1);
            Controls.Add(CbCidade);
            Controls.Add(CbBairro);
            Controls.Add(TxtEndereco);
            Controls.Add(CbEstadoCivil);
            Controls.Add(CbEstado);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(TxtCelular);
            Controls.Add(CEP);
            Controls.Add(DataNasc);
            Controls.Add(TxtDocumento);
            Controls.Add(FlAtivo);
            Controls.Add(TxtIbs);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(TxtEmail);
            Controls.Add(TxtNumEndereco);
            Controls.Add(TxtRg);
            Controls.Add(TxtNomeCliente);
            Controls.Add(TxtId);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(panel2);
            Font = new Font("Segoe UI", 11F);
            ForeColor = Color.SteelBlue;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCadCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Curso cadastro de cliente";
            Load += FrmCadCliente_Load;
            KeyDown += FrmCadCliente_KeyDown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox TxtNomeCliente;
        private TextBox TxtRg;
        private TextBox TxtNumEndereco;
        private TextBox TxtEmail;
        private Label label15;
        private Label label16;
        private TextBox TxtIbs;
        private RadioButton OpM;
        private RadioButton OpF;
        private RadioButton OpO;
        private CheckBox FlAtivo;
        private MaskedTextBox TxtDocumento;
        private MaskedTextBox DataNasc;
        private MaskedTextBox CEP;
        private MaskedTextBox TxtCelular;
        private Panel panel1;
        private Label label2;
        private ComboBox CbEstado;
        private ComboBox CbEstadoCivil;
        private ComboBox TxtEndereco;
        private ComboBox CbBairro;
        private ComboBox CbCidade;
        private PictureBox pictureBox1;
        private Button BtRemoverFoto;
        private Button BtFechar;
        private Button BtNovo;
        private Button BtSalvar;
        private Label label18;
        private Label label17;
        private Label label19;
        private Label label20;
        private Button BtAddFoto;
        private RadioButton OpCPF;
        private Panel panel2;
        private RadioButton OpCnpj;
        private Button button1;
        public TextBox TxtId;
        private Label LblConCep;
    }
}
