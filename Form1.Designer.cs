namespace TechStock
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Barra superior
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Panel pnlStatusBanco;
        private System.Windows.Forms.Label lblStatusBanco;

        // Faixa de 4 cartões KPI
        private System.Windows.Forms.TableLayoutPanel tlpKpis;
        private System.Windows.Forms.Panel pnlKpiTotal;
        private System.Windows.Forms.Label lblKpiTotalIcon;
        private System.Windows.Forms.Label lblKpiTotalTitulo;
        private System.Windows.Forms.Label lblKpiTotalValor;
        private System.Windows.Forms.Label lblKpiTotalSub;

        private System.Windows.Forms.Panel pnlKpiBaixo;
        private System.Windows.Forms.Label lblKpiBaixoIcon;
        private System.Windows.Forms.Label lblKpiBaixoTitulo;
        private System.Windows.Forms.Label lblKpiBaixoValor;
        private System.Windows.Forms.Label lblKpiBaixoSub;

        private System.Windows.Forms.Panel pnlKpiMargem;
        private System.Windows.Forms.Label lblKpiMargemIcon;
        private System.Windows.Forms.Label lblKpiMargemTitulo;
        private System.Windows.Forms.Label lblKpiMargemValor;
        private System.Windows.Forms.Label lblKpiMargemSub;

        private System.Windows.Forms.Panel pnlKpiEstoqueTotal;
        private System.Windows.Forms.Label lblKpiEstoqueTotalIcon;
        private System.Windows.Forms.Label lblKpiEstoqueTotalTitulo;
        private System.Windows.Forms.Label lblKpiEstoqueTotalValor;
        private System.Windows.Forms.Label lblKpiEstoqueTotalSub;

        // Painel esquerdo: Cadastro / Edição
        private System.Windows.Forms.Panel pnlCadastro;
        private System.Windows.Forms.Label lblTituloCadastro;
        private System.Windows.Forms.Label lblSubtituloCadastro;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblUnidade;
        private System.Windows.Forms.ComboBox cboUnidade;
        private System.Windows.Forms.Label lblPrecoCusto;
        private System.Windows.Forms.TextBox txtPrecoCusto;
        private System.Windows.Forms.Label lblPrecoVenda;
        private System.Windows.Forms.TextBox txtPrecoVenda;
        private System.Windows.Forms.Label lblEstoque;
        private System.Windows.Forms.NumericUpDown numEstoque;
        private System.Windows.Forms.Label lblEstoqueMinimo;
        private System.Windows.Forms.NumericUpDown numEstoqueMinimo;
        private System.Windows.Forms.Label lblMargemTitulo;
        private System.Windows.Forms.Label lblMargem;
        private System.Windows.Forms.Label lblAlertaEstoqueItem;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnLimpar;

        // Painel direito: Lista de Produtos / Operações
        private System.Windows.Forms.Panel pnlLista;
        private System.Windows.Forms.Label lblTituloLista;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Label lblCategoriasFiltro;
        private System.Windows.Forms.ComboBox cboFiltroCategoria;
        private System.Windows.Forms.Button btnNovoProduto;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.DataGridView dgvProdutos;

        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnidade;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCusto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVenda;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMargem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstoque;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstoqueMinimo;
        private System.Windows.Forms.DataGridViewButtonColumn colMais;
        private System.Windows.Forms.DataGridViewButtonColumn colMenos;
        private System.Windows.Forms.DataGridViewButtonColumn colAcaoEditar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescricao;

        // Barra de status inferior
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblRodape;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlTopo = new Panel();
            picLogo = new PictureBox();
            lblLogo = new Label();
            pnlStatusBanco = new Panel();
            lblStatusBanco = new Label();
            tlpKpis = new TableLayoutPanel();
            pnlKpiTotal = new Panel();
            lblKpiTotalIcon = new Label();
            lblKpiTotalTitulo = new Label();
            lblKpiTotalValor = new Label();
            lblKpiTotalSub = new Label();
            pnlKpiBaixo = new Panel();
            lblKpiBaixoIcon = new Label();
            lblKpiBaixoTitulo = new Label();
            lblKpiBaixoValor = new Label();
            lblKpiBaixoSub = new Label();
            pnlKpiMargem = new Panel();
            lblKpiMargemIcon = new Label();
            lblKpiMargemTitulo = new Label();
            lblKpiMargemValor = new Label();
            lblKpiMargemSub = new Label();
            pnlKpiEstoqueTotal = new Panel();
            lblKpiEstoqueTotalIcon = new Label();
            lblKpiEstoqueTotalTitulo = new Label();
            lblKpiEstoqueTotalValor = new Label();
            lblKpiEstoqueTotalSub = new Label();
            pnlCadastro = new Panel();
            lblTituloCadastro = new Label();
            lblSubtituloCadastro = new Label();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblDescricao = new Label();
            txtDescricao = new TextBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblUnidade = new Label();
            cboUnidade = new ComboBox();
            lblPrecoCusto = new Label();
            txtPrecoCusto = new TextBox();
            lblPrecoVenda = new Label();
            txtPrecoVenda = new TextBox();
            lblEstoque = new Label();
            numEstoque = new NumericUpDown();
            lblEstoqueMinimo = new Label();
            numEstoqueMinimo = new NumericUpDown();
            lblMargemTitulo = new Label();
            lblMargem = new Label();
            lblAlertaEstoqueItem = new Label();
            btnSalvar = new Button();
            btnEditar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            pnlLista = new Panel();
            lblTituloLista = new Label();
            txtPesquisa = new TextBox();
            lblCategoriasFiltro = new Label();
            cboFiltroCategoria = new ComboBox();
            btnNovoProduto = new Button();
            btnExportar = new Button();
            btnAtualizar = new Button();
            dgvProdutos = new DataGridView();
            colCodigo = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colUnidade = new DataGridViewTextBoxColumn();
            colCusto = new DataGridViewTextBoxColumn();
            colVenda = new DataGridViewTextBoxColumn();
            colMargem = new DataGridViewTextBoxColumn();
            colEstoque = new DataGridViewTextBoxColumn();
            colEstoqueMinimo = new DataGridViewTextBoxColumn();
            colMais = new DataGridViewButtonColumn();
            colMenos = new DataGridViewButtonColumn();
            colAcaoEditar = new DataGridViewButtonColumn();
            colId = new DataGridViewTextBoxColumn();
            colDescricao = new DataGridViewTextBoxColumn();
            pnlRodape = new Panel();
            lblRodape = new Label();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlStatusBanco.SuspendLayout();
            tlpKpis.SuspendLayout();
            pnlKpiTotal.SuspendLayout();
            pnlKpiBaixo.SuspendLayout();
            pnlKpiMargem.SuspendLayout();
            pnlKpiEstoqueTotal.SuspendLayout();
            pnlCadastro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEstoque).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).BeginInit();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTopo.BackColor = Color.White;
            pnlTopo.BorderStyle = BorderStyle.FixedSingle;
            pnlTopo.Controls.Add(picLogo);
            pnlTopo.Controls.Add(lblLogo);
            pnlTopo.Controls.Add(pnlStatusBanco);
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(1360, 62);
            pnlTopo.TabIndex = 0;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(22, 14);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(32, 32);
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(15, 23, 42);
            lblLogo.Location = new Point(60, 14);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(158, 41);
            lblLogo.TabIndex = 1;
            lblLogo.Text = "TechStock";
            // 
            // pnlStatusBanco
            // 
            pnlStatusBanco.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlStatusBanco.BackColor = Color.FromArgb(236, 253, 245);
            pnlStatusBanco.BorderStyle = BorderStyle.FixedSingle;
            pnlStatusBanco.Controls.Add(lblStatusBanco);
            pnlStatusBanco.Location = new Point(944, 14);
            pnlStatusBanco.Name = "pnlStatusBanco";
            pnlStatusBanco.Size = new Size(392, 34);
            pnlStatusBanco.TabIndex = 2;
            // 
            // lblStatusBanco
            // 
            lblStatusBanco.Dock = DockStyle.Fill;
            lblStatusBanco.Font = new Font("Segoe UI", 9.5F);
            lblStatusBanco.ForeColor = Color.FromArgb(21, 128, 61);
            lblStatusBanco.Location = new Point(0, 0);
            lblStatusBanco.Name = "lblStatusBanco";
            lblStatusBanco.Size = new Size(390, 32);
            lblStatusBanco.TabIndex = 0;
            lblStatusBanco.Text = "🗄 MySQL Conectado  |  Servidor: localhost:3306 (OK)";
            lblStatusBanco.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpKpis
            // 
            tlpKpis.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpKpis.ColumnCount = 4;
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.Controls.Add(pnlKpiTotal, 0, 0);
            tlpKpis.Controls.Add(pnlKpiBaixo, 1, 0);
            tlpKpis.Controls.Add(pnlKpiMargem, 2, 0);
            tlpKpis.Controls.Add(pnlKpiEstoqueTotal, 3, 0);
            tlpKpis.Location = new Point(16, 76);
            tlpKpis.Name = "tlpKpis";
            tlpKpis.RowCount = 1;
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpis.Size = new Size(1328, 102);
            tlpKpis.TabIndex = 1;
            // 
            // pnlKpiTotal
            // 
            pnlKpiTotal.BackColor = Color.White;
            pnlKpiTotal.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiTotal.Controls.Add(lblKpiTotalIcon);
            pnlKpiTotal.Controls.Add(lblKpiTotalTitulo);
            pnlKpiTotal.Controls.Add(lblKpiTotalValor);
            pnlKpiTotal.Controls.Add(lblKpiTotalSub);
            pnlKpiTotal.Dock = DockStyle.Fill;
            pnlKpiTotal.Location = new Point(4, 0);
            pnlKpiTotal.Margin = new Padding(4, 0, 8, 0);
            pnlKpiTotal.Name = "pnlKpiTotal";
            pnlKpiTotal.Size = new Size(320, 102);
            pnlKpiTotal.TabIndex = 0;
            // 
            // lblKpiTotalIcon
            // 
            lblKpiTotalIcon.BackColor = Color.FromArgb(239, 246, 255);
            lblKpiTotalIcon.Font = new Font("Segoe UI Emoji", 18F);
            lblKpiTotalIcon.ForeColor = Color.FromArgb(37, 99, 235);
            lblKpiTotalIcon.Location = new Point(22, 22);
            lblKpiTotalIcon.Name = "lblKpiTotalIcon";
            lblKpiTotalIcon.Size = new Size(52, 52);
            lblKpiTotalIcon.TabIndex = 0;
            lblKpiTotalIcon.Text = "📦";
            lblKpiTotalIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKpiTotalTitulo
            // 
            lblKpiTotalTitulo.AutoSize = true;
            lblKpiTotalTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKpiTotalTitulo.ForeColor = Color.FromArgb(51, 65, 85);
            lblKpiTotalTitulo.Location = new Point(88, 14);
            lblKpiTotalTitulo.Name = "lblKpiTotalTitulo";
            lblKpiTotalTitulo.Size = new Size(112, 21);
            lblKpiTotalTitulo.TabIndex = 1;
            lblKpiTotalTitulo.Text = "Total de Itens";
            // 
            // lblKpiTotalValor
            // 
            lblKpiTotalValor.AutoSize = true;
            lblKpiTotalValor.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiTotalValor.ForeColor = Color.FromArgb(15, 23, 42);
            lblKpiTotalValor.Location = new Point(86, 35);
            lblKpiTotalValor.Name = "lblKpiTotalValor";
            lblKpiTotalValor.Size = new Size(35, 41);
            lblKpiTotalValor.TabIndex = 2;
            lblKpiTotalValor.Text = "7";
            // 
            // lblKpiTotalSub
            // 
            lblKpiTotalSub.AutoSize = true;
            lblKpiTotalSub.Font = new Font("Segoe UI", 8.5F);
            lblKpiTotalSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiTotalSub.Location = new Point(88, 76);
            lblKpiTotalSub.Name = "lblKpiTotalSub";
            lblKpiTotalSub.Size = new Size(162, 20);
            lblKpiTotalSub.TabIndex = 3;
            lblKpiTotalSub.Text = "Cadastrados no MySQL";
            // 
            // pnlKpiBaixo
            // 
            pnlKpiBaixo.BackColor = Color.White;
            pnlKpiBaixo.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiBaixo.Controls.Add(lblKpiBaixoIcon);
            pnlKpiBaixo.Controls.Add(lblKpiBaixoTitulo);
            pnlKpiBaixo.Controls.Add(lblKpiBaixoValor);
            pnlKpiBaixo.Controls.Add(lblKpiBaixoSub);
            pnlKpiBaixo.Dock = DockStyle.Fill;
            pnlKpiBaixo.Location = new Point(340, 0);
            pnlKpiBaixo.Margin = new Padding(8, 0, 8, 0);
            pnlKpiBaixo.Name = "pnlKpiBaixo";
            pnlKpiBaixo.Size = new Size(316, 102);
            pnlKpiBaixo.TabIndex = 1;
            // 
            // lblKpiBaixoIcon
            // 
            lblKpiBaixoIcon.BackColor = Color.FromArgb(254, 242, 242);
            lblKpiBaixoIcon.Font = new Font("Segoe UI Emoji", 18F);
            lblKpiBaixoIcon.ForeColor = Color.FromArgb(220, 38, 38);
            lblKpiBaixoIcon.Location = new Point(22, 22);
            lblKpiBaixoIcon.Name = "lblKpiBaixoIcon";
            lblKpiBaixoIcon.Size = new Size(52, 52);
            lblKpiBaixoIcon.TabIndex = 0;
            lblKpiBaixoIcon.Text = "⚠";
            lblKpiBaixoIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKpiBaixoTitulo
            // 
            lblKpiBaixoTitulo.AutoSize = true;
            lblKpiBaixoTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKpiBaixoTitulo.ForeColor = Color.FromArgb(51, 65, 85);
            lblKpiBaixoTitulo.Location = new Point(88, 14);
            lblKpiBaixoTitulo.Name = "lblKpiBaixoTitulo";
            lblKpiBaixoTitulo.Size = new Size(152, 21);
            lblKpiBaixoTitulo.TabIndex = 1;
            lblKpiBaixoTitulo.Text = "Abaixo do Mínimo";
            // 
            // lblKpiBaixoValor
            // 
            lblKpiBaixoValor.AutoSize = true;
            lblKpiBaixoValor.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiBaixoValor.ForeColor = Color.FromArgb(220, 38, 38);
            lblKpiBaixoValor.Location = new Point(86, 35);
            lblKpiBaixoValor.Name = "lblKpiBaixoValor";
            lblKpiBaixoValor.Size = new Size(35, 41);
            lblKpiBaixoValor.TabIndex = 2;
            lblKpiBaixoValor.Text = "2";
            // 
            // lblKpiBaixoSub
            // 
            lblKpiBaixoSub.AutoSize = true;
            lblKpiBaixoSub.Font = new Font("Segoe UI", 8.5F);
            lblKpiBaixoSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiBaixoSub.Location = new Point(86, 76);
            lblKpiBaixoSub.Name = "lblKpiBaixoSub";
            lblKpiBaixoSub.Size = new Size(125, 20);
            lblKpiBaixoSub.TabIndex = 3;
            lblKpiBaixoSub.Text = "Requer reposição";
            // 
            // pnlKpiMargem
            // 
            pnlKpiMargem.BackColor = Color.White;
            pnlKpiMargem.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiMargem.Controls.Add(lblKpiMargemIcon);
            pnlKpiMargem.Controls.Add(lblKpiMargemTitulo);
            pnlKpiMargem.Controls.Add(lblKpiMargemValor);
            pnlKpiMargem.Controls.Add(lblKpiMargemSub);
            pnlKpiMargem.Dock = DockStyle.Fill;
            pnlKpiMargem.Location = new Point(672, 0);
            pnlKpiMargem.Margin = new Padding(8, 0, 8, 0);
            pnlKpiMargem.Name = "pnlKpiMargem";
            pnlKpiMargem.Size = new Size(316, 102);
            pnlKpiMargem.TabIndex = 2;
            // 
            // lblKpiMargemIcon
            // 
            lblKpiMargemIcon.BackColor = Color.FromArgb(236, 254, 255);
            lblKpiMargemIcon.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiMargemIcon.ForeColor = Color.FromArgb(8, 145, 178);
            lblKpiMargemIcon.Location = new Point(22, 22);
            lblKpiMargemIcon.Name = "lblKpiMargemIcon";
            lblKpiMargemIcon.Size = new Size(52, 52);
            lblKpiMargemIcon.TabIndex = 0;
            lblKpiMargemIcon.Text = "%";
            lblKpiMargemIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKpiMargemTitulo
            // 
            lblKpiMargemTitulo.AutoSize = true;
            lblKpiMargemTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKpiMargemTitulo.ForeColor = Color.FromArgb(51, 65, 85);
            lblKpiMargemTitulo.Location = new Point(88, 14);
            lblKpiMargemTitulo.Name = "lblKpiMargemTitulo";
            lblKpiMargemTitulo.Size = new Size(126, 21);
            lblKpiMargemTitulo.TabIndex = 1;
            lblKpiMargemTitulo.Text = "Margem Média";
            // 
            // lblKpiMargemValor
            // 
            lblKpiMargemValor.AutoSize = true;
            lblKpiMargemValor.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiMargemValor.ForeColor = Color.FromArgb(14, 116, 144);
            lblKpiMargemValor.Location = new Point(86, 35);
            lblKpiMargemValor.Name = "lblKpiMargemValor";
            lblKpiMargemValor.Size = new Size(103, 41);
            lblKpiMargemValor.TabIndex = 2;
            lblKpiMargemValor.Text = "40,2%";
            // 
            // lblKpiMargemSub
            // 
            lblKpiMargemSub.AutoSize = true;
            lblKpiMargemSub.Font = new Font("Segoe UI", 8.5F);
            lblKpiMargemSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiMargemSub.Location = new Point(88, 76);
            lblKpiMargemSub.Name = "lblKpiMargemSub";
            lblKpiMargemSub.Size = new Size(140, 20);
            lblKpiMargemSub.TabIndex = 3;
            lblKpiMargemSub.Text = "Rentabilidade geral";
            // 
            // pnlKpiEstoqueTotal
            // 
            pnlKpiEstoqueTotal.BackColor = Color.White;
            pnlKpiEstoqueTotal.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiEstoqueTotal.Controls.Add(lblKpiEstoqueTotalIcon);
            pnlKpiEstoqueTotal.Controls.Add(lblKpiEstoqueTotalTitulo);
            pnlKpiEstoqueTotal.Controls.Add(lblKpiEstoqueTotalValor);
            pnlKpiEstoqueTotal.Controls.Add(lblKpiEstoqueTotalSub);
            pnlKpiEstoqueTotal.Dock = DockStyle.Fill;
            pnlKpiEstoqueTotal.Location = new Point(1004, 0);
            pnlKpiEstoqueTotal.Margin = new Padding(8, 0, 4, 0);
            pnlKpiEstoqueTotal.Name = "pnlKpiEstoqueTotal";
            pnlKpiEstoqueTotal.Size = new Size(320, 102);
            pnlKpiEstoqueTotal.TabIndex = 3;
            // 
            // lblKpiEstoqueTotalIcon
            // 
            lblKpiEstoqueTotalIcon.BackColor = Color.FromArgb(241, 245, 249);
            lblKpiEstoqueTotalIcon.Font = new Font("Segoe UI Emoji", 17F);
            lblKpiEstoqueTotalIcon.ForeColor = Color.FromArgb(51, 65, 85);
            lblKpiEstoqueTotalIcon.Location = new Point(22, 22);
            lblKpiEstoqueTotalIcon.Name = "lblKpiEstoqueTotalIcon";
            lblKpiEstoqueTotalIcon.Size = new Size(52, 52);
            lblKpiEstoqueTotalIcon.TabIndex = 0;
            lblKpiEstoqueTotalIcon.Text = "📈";
            lblKpiEstoqueTotalIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKpiEstoqueTotalTitulo
            // 
            lblKpiEstoqueTotalTitulo.AutoSize = true;
            lblKpiEstoqueTotalTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblKpiEstoqueTotalTitulo.ForeColor = Color.FromArgb(51, 65, 85);
            lblKpiEstoqueTotalTitulo.Location = new Point(88, 14);
            lblKpiEstoqueTotalTitulo.Name = "lblKpiEstoqueTotalTitulo";
            lblKpiEstoqueTotalTitulo.Size = new Size(148, 21);
            lblKpiEstoqueTotalTitulo.TabIndex = 1;
            lblKpiEstoqueTotalTitulo.Text = "Estoque Total (R$)";
            // 
            // lblKpiEstoqueTotalValor
            // 
            lblKpiEstoqueTotalValor.AutoSize = true;
            lblKpiEstoqueTotalValor.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblKpiEstoqueTotalValor.ForeColor = Color.FromArgb(15, 23, 42);
            lblKpiEstoqueTotalValor.Location = new Point(86, 37);
            lblKpiEstoqueTotalValor.Name = "lblKpiEstoqueTotalValor";
            lblKpiEstoqueTotalValor.Size = new Size(187, 38);
            lblKpiEstoqueTotalValor.TabIndex = 2;
            lblKpiEstoqueTotalValor.Text = "R$ 42.150,00";
            // 
            // lblKpiEstoqueTotalSub
            // 
            lblKpiEstoqueTotalSub.AutoSize = true;
            lblKpiEstoqueTotalSub.Font = new Font("Segoe UI", 8.5F);
            lblKpiEstoqueTotalSub.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiEstoqueTotalSub.Location = new Point(88, 70);
            lblKpiEstoqueTotalSub.Name = "lblKpiEstoqueTotalSub";
            lblKpiEstoqueTotalSub.Size = new Size(137, 20);
            lblKpiEstoqueTotalSub.TabIndex = 3;
            lblKpiEstoqueTotalSub.Text = "Custo de inventário";
            // 
            // pnlCadastro
            // 
            pnlCadastro.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            pnlCadastro.BackColor = Color.White;
            pnlCadastro.BorderStyle = BorderStyle.FixedSingle;
            pnlCadastro.Controls.Add(lblTituloCadastro);
            pnlCadastro.Controls.Add(lblSubtituloCadastro);
            pnlCadastro.Controls.Add(lblCodigo);
            pnlCadastro.Controls.Add(txtCodigo);
            pnlCadastro.Controls.Add(lblNome);
            pnlCadastro.Controls.Add(txtNome);
            pnlCadastro.Controls.Add(lblDescricao);
            pnlCadastro.Controls.Add(txtDescricao);
            pnlCadastro.Controls.Add(lblCategoria);
            pnlCadastro.Controls.Add(cboCategoria);
            pnlCadastro.Controls.Add(lblUnidade);
            pnlCadastro.Controls.Add(cboUnidade);
            pnlCadastro.Controls.Add(lblPrecoCusto);
            pnlCadastro.Controls.Add(txtPrecoCusto);
            pnlCadastro.Controls.Add(lblPrecoVenda);
            pnlCadastro.Controls.Add(txtPrecoVenda);
            pnlCadastro.Controls.Add(lblEstoque);
            pnlCadastro.Controls.Add(numEstoque);
            pnlCadastro.Controls.Add(lblEstoqueMinimo);
            pnlCadastro.Controls.Add(numEstoqueMinimo);
            pnlCadastro.Controls.Add(lblMargemTitulo);
            pnlCadastro.Controls.Add(lblMargem);
            pnlCadastro.Controls.Add(lblAlertaEstoqueItem);
            pnlCadastro.Controls.Add(btnSalvar);
            pnlCadastro.Controls.Add(btnEditar);
            pnlCadastro.Controls.Add(btnExcluir);
            pnlCadastro.Controls.Add(btnLimpar);
            pnlCadastro.Location = new Point(20, 194);
            pnlCadastro.Name = "pnlCadastro";
            pnlCadastro.Size = new Size(366, 526);
            pnlCadastro.TabIndex = 2;
            // 
            // lblTituloCadastro
            // 
            lblTituloCadastro.AutoSize = true;
            lblTituloCadastro.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTituloCadastro.ForeColor = Color.FromArgb(15, 23, 42);
            lblTituloCadastro.Location = new Point(16, 14);
            lblTituloCadastro.Name = "lblTituloCadastro";
            lblTituloCadastro.Size = new Size(196, 30);
            lblTituloCadastro.TabIndex = 0;
            lblTituloCadastro.Text = "Cadastro / Edição";
            // 
            // lblSubtituloCadastro
            // 
            lblSubtituloCadastro.AutoSize = true;
            lblSubtituloCadastro.Font = new Font("Segoe UI", 9F);
            lblSubtituloCadastro.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtituloCadastro.Location = new Point(17, 40);
            lblSubtituloCadastro.Name = "lblSubtituloCadastro";
            lblSubtituloCadastro.Size = new Size(200, 20);
            lblSubtituloCadastro.TabIndex = 1;
            lblSubtituloCadastro.Text = "Código: 003 • Mouse sem fio";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCodigo.ForeColor = Color.FromArgb(51, 65, 85);
            lblCodigo.Location = new Point(16, 68);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(76, 21);
            lblCodigo.TabIndex = 2;
            lblCodigo.Text = "Código *";
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.FromArgb(248, 250, 252);
            txtCodigo.Font = new Font("Segoe UI", 10F);
            txtCodigo.Location = new Point(17, 89);
            txtCodigo.MaxLength = 30;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(80, 30);
            txtCodigo.TabIndex = 1;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblNome.ForeColor = Color.FromArgb(51, 65, 85);
            lblNome.Location = new Point(108, 68);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(68, 21);
            lblNome.TabIndex = 3;
            lblNome.Text = "Nome *";
            // 
            // txtNome
            // 
            txtNome.Font = new Font("Segoe UI", 10F);
            txtNome.Location = new Point(109, 89);
            txtNome.MaxLength = 150;
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(238, 30);
            txtNome.TabIndex = 2;
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescricao.ForeColor = Color.FromArgb(51, 65, 85);
            lblDescricao.Location = new Point(16, 124);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(84, 21);
            lblDescricao.TabIndex = 4;
            lblDescricao.Text = "Descrição";
            // 
            // txtDescricao
            // 
            txtDescricao.Font = new Font("Segoe UI", 10F);
            txtDescricao.Location = new Point(17, 145);
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(330, 30);
            txtDescricao.TabIndex = 3;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCategoria.ForeColor = Color.FromArgb(51, 65, 85);
            lblCategoria.Location = new Point(16, 182);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(95, 21);
            lblCategoria.TabIndex = 5;
            lblCategoria.Text = "Categoria *";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.Font = new Font("Segoe UI", 10F);
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Items.AddRange(new object[] { "Informática", "Periféricos", "Acessórios", "Redes", "Software", "Outros" });
            cboCategoria.Location = new Point(17, 203);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(160, 31);
            cboCategoria.TabIndex = 4;
            // 
            // lblUnidade
            // 
            lblUnidade.AutoSize = true;
            lblUnidade.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUnidade.ForeColor = Color.FromArgb(51, 65, 85);
            lblUnidade.Location = new Point(188, 182);
            lblUnidade.Name = "lblUnidade";
            lblUnidade.Size = new Size(86, 21);
            lblUnidade.TabIndex = 6;
            lblUnidade.Text = "Unidade *";
            // 
            // cboUnidade
            // 
            cboUnidade.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnidade.Font = new Font("Segoe UI", 10F);
            cboUnidade.FormattingEnabled = true;
            cboUnidade.Items.AddRange(new object[] { "UN", "KG", "LT", "CX" });
            cboUnidade.Location = new Point(189, 203);
            cboUnidade.Name = "cboUnidade";
            cboUnidade.Size = new Size(158, 31);
            cboUnidade.TabIndex = 5;
            // 
            // lblPrecoCusto
            // 
            lblPrecoCusto.AutoSize = true;
            lblPrecoCusto.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrecoCusto.ForeColor = Color.FromArgb(51, 65, 85);
            lblPrecoCusto.Location = new Point(16, 240);
            lblPrecoCusto.Name = "lblPrecoCusto";
            lblPrecoCusto.Size = new Size(64, 21);
            lblPrecoCusto.TabIndex = 7;
            lblPrecoCusto.Text = "Custo *";
            // 
            // txtPrecoCusto
            // 
            txtPrecoCusto.Font = new Font("Segoe UI", 10F);
            txtPrecoCusto.Location = new Point(17, 261);
            txtPrecoCusto.Name = "txtPrecoCusto";
            txtPrecoCusto.Size = new Size(160, 30);
            txtPrecoCusto.TabIndex = 6;
            txtPrecoCusto.Text = "0,00";
            // 
            // lblPrecoVenda
            // 
            lblPrecoVenda.AutoSize = true;
            lblPrecoVenda.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrecoVenda.ForeColor = Color.FromArgb(51, 65, 85);
            lblPrecoVenda.Location = new Point(188, 240);
            lblPrecoVenda.Name = "lblPrecoVenda";
            lblPrecoVenda.Size = new Size(69, 21);
            lblPrecoVenda.TabIndex = 8;
            lblPrecoVenda.Text = "Venda *";
            // 
            // txtPrecoVenda
            // 
            txtPrecoVenda.Font = new Font("Segoe UI", 10F);
            txtPrecoVenda.Location = new Point(189, 261);
            txtPrecoVenda.Name = "txtPrecoVenda";
            txtPrecoVenda.Size = new Size(158, 30);
            txtPrecoVenda.TabIndex = 7;
            txtPrecoVenda.Text = "0,00";
            // 
            // lblEstoque
            // 
            lblEstoque.AutoSize = true;
            lblEstoque.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstoque.ForeColor = Color.FromArgb(51, 65, 85);
            lblEstoque.Location = new Point(16, 298);
            lblEstoque.Name = "lblEstoque";
            lblEstoque.Size = new Size(82, 21);
            lblEstoque.TabIndex = 9;
            lblEstoque.Text = "Estoque *";
            // 
            // numEstoque
            // 
            numEstoque.Font = new Font("Segoe UI", 10F);
            numEstoque.Location = new Point(17, 319);
            numEstoque.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numEstoque.Name = "numEstoque";
            numEstoque.Size = new Size(160, 30);
            numEstoque.TabIndex = 8;
            // 
            // lblEstoqueMinimo
            // 
            lblEstoqueMinimo.AutoSize = true;
            lblEstoqueMinimo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblEstoqueMinimo.ForeColor = Color.FromArgb(51, 65, 85);
            lblEstoqueMinimo.Location = new Point(188, 298);
            lblEstoqueMinimo.Name = "lblEstoqueMinimo";
            lblEstoqueMinimo.Size = new Size(146, 21);
            lblEstoqueMinimo.TabIndex = 10;
            lblEstoqueMinimo.Text = "Estoque Mínimo *";
            // 
            // numEstoqueMinimo
            // 
            numEstoqueMinimo.Font = new Font("Segoe UI", 10F);
            numEstoqueMinimo.Location = new Point(189, 319);
            numEstoqueMinimo.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numEstoqueMinimo.Name = "numEstoqueMinimo";
            numEstoqueMinimo.Size = new Size(158, 30);
            numEstoqueMinimo.TabIndex = 9;
            numEstoqueMinimo.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblMargemTitulo
            // 
            lblMargemTitulo.AutoSize = true;
            lblMargemTitulo.Font = new Font("Segoe UI", 9F);
            lblMargemTitulo.ForeColor = Color.FromArgb(51, 65, 85);
            lblMargemTitulo.Location = new Point(16, 360);
            lblMargemTitulo.Name = "lblMargemTitulo";
            lblMargemTitulo.Size = new Size(129, 20);
            lblMargemTitulo.TabIndex = 11;
            lblMargemTitulo.Text = "Margem de Lucro:";
            // 
            // lblMargem
            // 
            lblMargem.AutoSize = true;
            lblMargem.BackColor = Color.FromArgb(220, 252, 231);
            lblMargem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMargem.ForeColor = Color.FromArgb(21, 128, 61);
            lblMargem.Location = new Point(124, 358);
            lblMargem.Name = "lblMargem";
            lblMargem.Padding = new Padding(5, 2, 5, 2);
            lblMargem.Size = new Size(54, 24);
            lblMargem.TabIndex = 12;
            lblMargem.Text = "0,0%";
            // 
            // lblAlertaEstoqueItem
            // 
            lblAlertaEstoqueItem.AutoSize = true;
            lblAlertaEstoqueItem.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblAlertaEstoqueItem.ForeColor = Color.FromArgb(180, 83, 9);
            lblAlertaEstoqueItem.Location = new Point(189, 358);
            lblAlertaEstoqueItem.Name = "lblAlertaEstoqueItem";
            lblAlertaEstoqueItem.Size = new Size(143, 20);
            lblAlertaEstoqueItem.TabIndex = 13;
            lblAlertaEstoqueItem.Text = "Minimo 5 unidades";
            lblAlertaEstoqueItem.Visible = false;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(16, 185, 129);
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.Location = new Point(17, 404);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(160, 38);
            btnSalvar.TabIndex = 10;
            btnSalvar.Text = "✔ Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(37, 99, 235);
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEditar.ForeColor = Color.White;
            btnEditar.Location = new Point(189, 404);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(158, 38);
            btnEditar.TabIndex = 11;
            btnEditar.Text = "✎ Atualizar";
            btnEditar.UseVisualStyleBackColor = false;
            // 
            // btnExcluir
            // 
            btnExcluir.BackColor = Color.FromArgb(254, 202, 202);
            btnExcluir.Cursor = Cursors.Hand;
            btnExcluir.FlatAppearance.BorderColor = Color.FromArgb(252, 165, 165);
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.FromArgb(185, 28, 28);
            btnExcluir.Location = new Point(17, 452);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(160, 38);
            btnExcluir.TabIndex = 12;
            btnExcluir.Text = "🗑 Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.White;
            btnLimpar.Cursor = Cursors.Hand;
            btnLimpar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpar.ForeColor = Color.FromArgb(51, 65, 85);
            btnLimpar.Location = new Point(189, 452);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(158, 38);
            btnLimpar.TabIndex = 13;
            btnLimpar.Text = "↻ Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            // 
            // pnlLista
            // 
            pnlLista.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlLista.BackColor = Color.White;
            pnlLista.BorderStyle = BorderStyle.FixedSingle;
            pnlLista.Controls.Add(lblTituloLista);
            pnlLista.Controls.Add(txtPesquisa);
            pnlLista.Controls.Add(lblCategoriasFiltro);
            pnlLista.Controls.Add(cboFiltroCategoria);
            pnlLista.Controls.Add(btnNovoProduto);
            pnlLista.Controls.Add(btnExportar);
            pnlLista.Controls.Add(btnAtualizar);
            pnlLista.Controls.Add(dgvProdutos);
            pnlLista.Location = new Point(404, 194);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(936, 526);
            pnlLista.TabIndex = 3;
            // 
            // lblTituloLista
            // 
            lblTituloLista.AutoSize = true;
            lblTituloLista.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTituloLista.ForeColor = Color.FromArgb(15, 23, 42);
            lblTituloLista.Location = new Point(18, 14);
            lblTituloLista.Name = "lblTituloLista";
            lblTituloLista.Size = new Size(326, 30);
            lblTituloLista.TabIndex = 0;
            lblTituloLista.Text = "Lista de Produtos / Operações";
            // 
            // txtPesquisa
            // 
            txtPesquisa.BorderStyle = BorderStyle.FixedSingle;
            txtPesquisa.Font = new Font("Segoe UI", 10F);
            txtPesquisa.Location = new Point(18, 52);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.PlaceholderText = "🔍 Pesquisar produto por nome ou código...";
            txtPesquisa.Size = new Size(305, 30);
            txtPesquisa.TabIndex = 0;
            // 
            // lblCategoriasFiltro
            // 
            lblCategoriasFiltro.AutoSize = true;
            lblCategoriasFiltro.Font = new Font("Segoe UI", 9F);
            lblCategoriasFiltro.ForeColor = Color.FromArgb(71, 85, 105);
            lblCategoriasFiltro.Location = new Point(335, 34);
            lblCategoriasFiltro.Name = "lblCategoriasFiltro";
            lblCategoriasFiltro.Size = new Size(83, 20);
            lblCategoriasFiltro.TabIndex = 1;
            lblCategoriasFiltro.Text = "Categorias:";
            // 
            // cboFiltroCategoria
            // 
            cboFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroCategoria.Font = new Font("Segoe UI", 9.5F);
            cboFiltroCategoria.FormattingEnabled = true;
            cboFiltroCategoria.Items.AddRange(new object[] { "Todas", "Informática", "Periféricos", "Acessórios", "Redes", "Software", "Outros" });
            cboFiltroCategoria.Location = new Point(335, 53);
            cboFiltroCategoria.Name = "cboFiltroCategoria";
            cboFiltroCategoria.Size = new Size(115, 29);
            cboFiltroCategoria.TabIndex = 1;
            // 
            // btnNovoProduto
            // 
            btnNovoProduto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNovoProduto.BackColor = Color.FromArgb(37, 99, 235);
            btnNovoProduto.Cursor = Cursors.Hand;
            btnNovoProduto.FlatAppearance.BorderSize = 0;
            btnNovoProduto.FlatStyle = FlatStyle.Flat;
            btnNovoProduto.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNovoProduto.ForeColor = Color.White;
            btnNovoProduto.Location = new Point(466, 50);
            btnNovoProduto.Name = "btnNovoProduto";
            btnNovoProduto.Size = new Size(134, 32);
            btnNovoProduto.TabIndex = 2;
            btnNovoProduto.Text = "+ Novo Produto";
            btnNovoProduto.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.BackColor = Color.White;
            btnExportar.Cursor = Cursors.Hand;
            btnExportar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Font = new Font("Segoe UI", 9.5F);
            btnExportar.ForeColor = Color.FromArgb(30, 41, 59);
            btnExportar.Location = new Point(610, 50);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(162, 32);
            btnExportar.TabIndex = 3;
            btnExportar.Text = "⬇ Exportar (CSV)";
            btnExportar.UseVisualStyleBackColor = false;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAtualizar.BackColor = Color.White;
            btnAtualizar.Cursor = Cursors.Hand;
            btnAtualizar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Font = new Font("Segoe UI", 9.5F);
            btnAtualizar.ForeColor = Color.FromArgb(30, 41, 59);
            btnAtualizar.Location = new Point(782, 50);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(136, 32);
            btnAtualizar.TabIndex = 4;
            btnAtualizar.Text = "↻ Atualizar MySQL";
            btnAtualizar.UseVisualStyleBackColor = false;
            // 
            // dgvProdutos
            // 
            dgvProdutos.AllowUserToAddRows = false;
            dgvProdutos.AllowUserToDeleteRows = false;
            dgvProdutos.AllowUserToResizeRows = false;
            dgvProdutos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProdutos.BackgroundColor = Color.White;
            dgvProdutos.BorderStyle = BorderStyle.None;
            dgvProdutos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProdutos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dgvProdutos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProdutos.ColumnHeadersHeight = 36;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProdutos.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNome, colCategoria, colUnidade, colCusto, colVenda, colMargem, colEstoque, colEstoqueMinimo, colMais, colMenos, colAcaoEditar, colId, colDescricao });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle4.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvProdutos.DefaultCellStyle = dataGridViewCellStyle4;
            dgvProdutos.EnableHeadersVisualStyles = false;
            dgvProdutos.GridColor = Color.FromArgb(226, 232, 240);
            dgvProdutos.Location = new Point(18, 96);
            dgvProdutos.MultiSelect = false;
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.ReadOnly = true;
            dgvProdutos.RowHeadersVisible = false;
            dgvProdutos.RowHeadersWidth = 51;
            dgvProdutos.RowTemplate.Height = 44;
            dgvProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProdutos.Size = new Size(900, 412);
            dgvProdutos.TabIndex = 5;
            // 
            // colCodigo
            // 
            colCodigo.FillWeight = 8F;
            colCodigo.HeaderText = "Código";
            colCodigo.MinimumWidth = 6;
            colCodigo.Name = "colCodigo";
            colCodigo.ReadOnly = true;
            // 
            // colNome
            // 
            colNome.FillWeight = 22F;
            colNome.HeaderText = "Nome";
            colNome.MinimumWidth = 6;
            colNome.Name = "colNome";
            colNome.ReadOnly = true;
            // 
            // colCategoria
            // 
            colCategoria.FillWeight = 13F;
            colCategoria.HeaderText = "Categoria";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            // 
            // colUnidade
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colUnidade.DefaultCellStyle = dataGridViewCellStyle2;
            colUnidade.FillWeight = 6F;
            colUnidade.HeaderText = "Un.";
            colUnidade.MinimumWidth = 6;
            colUnidade.Name = "colUnidade";
            colUnidade.ReadOnly = true;
            // 
            // colCusto
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N2";
            colCusto.DefaultCellStyle = dataGridViewCellStyle3;
            colCusto.FillWeight = 11F;
            colCusto.HeaderText = "Custo";
            colCusto.MinimumWidth = 6;
            colCusto.Name = "colCusto";
            colCusto.ReadOnly = true;
            // 
            // colVenda
            // 
            colVenda.DefaultCellStyle = dataGridViewCellStyle3;
            colVenda.FillWeight = 11F;
            colVenda.HeaderText = "Venda";
            colVenda.MinimumWidth = 6;
            colVenda.Name = "colVenda";
            colVenda.ReadOnly = true;
            // 
            // colMargem
            // 
            colMargem.DefaultCellStyle = dataGridViewCellStyle2;
            colMargem.FillWeight = 9F;
            colMargem.HeaderText = "Margem";
            colMargem.MinimumWidth = 6;
            colMargem.Name = "colMargem";
            colMargem.ReadOnly = true;
            // 
            // colEstoque
            // 
            colEstoque.DefaultCellStyle = dataGridViewCellStyle2;
            colEstoque.FillWeight = 8F;
            colEstoque.HeaderText = "Estoque";
            colEstoque.MinimumWidth = 6;
            colEstoque.Name = "colEstoque";
            colEstoque.ReadOnly = true;
            // 
            // colEstoqueMinimo
            // 
            colEstoqueMinimo.DefaultCellStyle = dataGridViewCellStyle2;
            colEstoqueMinimo.FillWeight = 8F;
            colEstoqueMinimo.HeaderText = "Mínimo";
            colEstoqueMinimo.MinimumWidth = 6;
            colEstoqueMinimo.Name = "colEstoqueMinimo";
            colEstoqueMinimo.ReadOnly = true;
            // 
            // colMais
            // 
            colMais.FillWeight = 5F;
            colMais.FlatStyle = FlatStyle.Flat;
            colMais.HeaderText = "";
            colMais.MinimumWidth = 6;
            colMais.Name = "colMais";
            colMais.ReadOnly = true;
            colMais.Text = "+1";
            colMais.UseColumnTextForButtonValue = true;
            // 
            // colMenos
            // 
            colMenos.FillWeight = 5F;
            colMenos.FlatStyle = FlatStyle.Flat;
            colMenos.HeaderText = "Ações";
            colMenos.MinimumWidth = 6;
            colMenos.Name = "colMenos";
            colMenos.ReadOnly = true;
            colMenos.Text = "-1";
            colMenos.UseColumnTextForButtonValue = true;
            // 
            // colAcaoEditar
            // 
            colAcaoEditar.FillWeight = 5F;
            colAcaoEditar.FlatStyle = FlatStyle.Flat;
            colAcaoEditar.HeaderText = "";
            colAcaoEditar.MinimumWidth = 6;
            colAcaoEditar.Name = "colAcaoEditar";
            colAcaoEditar.ReadOnly = true;
            colAcaoEditar.Text = "✎";
            colAcaoEditar.UseColumnTextForButtonValue = true;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colDescricao
            // 
            colDescricao.HeaderText = "Descrição";
            colDescricao.MinimumWidth = 6;
            colDescricao.Name = "colDescricao";
            colDescricao.ReadOnly = true;
            colDescricao.Visible = false;
            // 
            // pnlRodape
            // 
            pnlRodape.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlRodape.BackColor = Color.FromArgb(248, 250, 252);
            pnlRodape.BorderStyle = BorderStyle.FixedSingle;
            pnlRodape.Controls.Add(lblRodape);
            pnlRodape.Location = new Point(0, 732);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(1360, 32);
            pnlRodape.TabIndex = 4;
            // 
            // lblRodape
            // 
            lblRodape.AutoSize = true;
            lblRodape.Font = new Font("Segoe UI", 9F);
            lblRodape.ForeColor = Color.FromArgb(71, 85, 105);
            lblRodape.Location = new Point(20, 7);
            lblRodape.Name = "lblRodape";
            lblRodape.Size = new Size(913, 20);
            lblRodape.TabIndex = 0;
            lblRodape.Text = "Banco de Dados MySQL Conectado  •  Host: 127.0.0.1  •  7 produtos cadastrados  •  Linhas vermelhas indicam estoque abaixo do mínimo";
            // 
            // Form1
            // 
            AcceptButton = btnSalvar;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1360, 764);
            Controls.Add(pnlTopo);
            Controls.Add(tlpKpis);
            Controls.Add(pnlCadastro);
            Controls.Add(pnlLista);
            Controls.Add(pnlRodape);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1160, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TechStock - Controle de Produtos";
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlStatusBanco.ResumeLayout(false);
            tlpKpis.ResumeLayout(false);
            pnlKpiTotal.ResumeLayout(false);
            pnlKpiTotal.PerformLayout();
            pnlKpiBaixo.ResumeLayout(false);
            pnlKpiBaixo.PerformLayout();
            pnlKpiMargem.ResumeLayout(false);
            pnlKpiMargem.PerformLayout();
            pnlKpiEstoqueTotal.ResumeLayout(false);
            pnlKpiEstoqueTotal.PerformLayout();
            pnlCadastro.ResumeLayout(false);
            pnlCadastro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEstoque).EndInit();
            ((System.ComponentModel.ISupportInitialize)numEstoqueMinimo).EndInit();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            pnlRodape.ResumeLayout(false);
            pnlRodape.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
