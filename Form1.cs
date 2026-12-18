using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using TechStock.DAO;
using TechStock.Models;

namespace TechStock
{
    /// <summary>
    /// Formulário principal do TechStock conectado ao banco de dados MySQL (banco_produtos).
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly ProdutoDAO _produtoDAO = new ProdutoDAO();
        private List<Produto> _produtosVisiveis = new List<Produto>();
        private int? _idSelecionado = null;
        private string _proximoCodigo = "001";
        private bool _formatandoPreco = false;
        private bool _selecionarPrecoAoClicar = false;
        private bool _selecionarCodigoAoClicar = false;

        public Form1()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        private void ConfigurarEventos()
        {
            picLogo.Paint += PicLogo_Paint;
            Load += Form1_Load;

            txtPesquisa.TextChanged += (_, _) => CarregarProdutosDoBanco();
            txtPesquisa.KeyDown += TxtPesquisa_KeyDown;
            cboFiltroCategoria.SelectedIndexChanged += (_, _) => CarregarProdutosDoBanco();

            txtCodigo.Enter += Codigo_Enter;
            txtCodigo.MouseUp += Codigo_MouseUp;
            txtCodigo.KeyDown += TxtCodigo_KeyDown;

            txtPrecoCusto.TextChanged += Preco_TextChanged;
            txtPrecoVenda.TextChanged += Preco_TextChanged;
            txtPrecoCusto.KeyPress += Precos_KeyPress;
            txtPrecoVenda.KeyPress += Precos_KeyPress;
            txtPrecoCusto.Enter += Preco_Enter;
            txtPrecoVenda.Enter += Preco_Enter;
            txtPrecoCusto.MouseUp += Preco_MouseUp;
            txtPrecoVenda.MouseUp += Preco_MouseUp;
            numEstoque.ValueChanged += (_, _) => AtualizarMargemEAlertaFormulario();
            numEstoqueMinimo.ValueChanged += (_, _) => AtualizarMargemEAlertaFormulario();

            dgvProdutos.CellFormatting += DgvProdutos_CellFormatting;
            dgvProdutos.CellClick += DgvProdutos_CellClick;
            dgvProdutos.CellContentClick += DgvProdutos_CellContentClick;

            btnLimpar.Click += (_, _) => LimparFormulario();
            btnNovoProduto.Click += (_, _) => { LimparFormulario(); txtNome.Focus(); };
            btnSalvar.Click += BtnSalvar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnAtualizar.Click += (_, _) => CarregarProdutosDoBanco(mostrarErro: true);
            btnExportar.Click += BtnExportar_Click;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            cboFiltroCategoria.SelectedIndex = 0; // "Todas"
            CarregarProdutosDoBanco(mostrarErro: true);
            LimparFormulario();
        }

        private void PicLogo_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using Pen caneta = new Pen(ColorTranslator.FromHtml("#1D4ED8"), 2f);
            Point top = new Point(16, 4);
            Point right = new Point(27, 10);
            Point bottom = new Point(16, 16);
            Point left = new Point(5, 10);
            Point bRight = new Point(27, 22);
            Point bBottom = new Point(16, 28);
            Point bLeft = new Point(5, 22);

            e.Graphics.DrawPolygon(caneta, new[] { top, right, bottom, left });
            e.Graphics.DrawLine(caneta, left, bLeft);
            e.Graphics.DrawLine(caneta, bottom, bBottom);
            e.Graphics.DrawLine(caneta, right, bRight);
            e.Graphics.DrawLine(caneta, bLeft, bBottom);
            e.Graphics.DrawLine(caneta, bBottom, bRight);
        }

        private void AtualizarStatusConexao(bool conectado, int totalProdutos, string? detalheErro = null)
        {
            if (conectado)
            {
                pnlStatusBanco.BackColor = ColorTranslator.FromHtml("#ECFDF5");
                lblStatusBanco.ForeColor = ColorTranslator.FromHtml("#15803D");
                lblStatusBanco.Text = "🗄 MySQL Conectado  |  Servidor: localhost:3306 (OK)";
                lblRodape.Text = $"Banco de Dados MySQL Conectado  •  Host: localhost  •  {totalProdutos} produtos listados  •  Linhas vermelhas indicam estoque abaixo do mínimo";
            }
            else
            {
                pnlStatusBanco.BackColor = ColorTranslator.FromHtml("#FEF2F2");
                lblStatusBanco.ForeColor = ColorTranslator.FromHtml("#B91C1C");
                lblStatusBanco.Text = "⚠ MySQL Desconectado  |  Verifique ConexaoBD.cs";
                lblRodape.Text = $"Falha ao conectar no MySQL: {detalheErro ?? "verifique servidor e senha em ConexaoBD.cs"}";
            }
        }

        private void CarregarProdutosDoBanco(bool mostrarErro = false)
        {
            try
            {
                string termo = txtPesquisa.Text.Trim();
                string categoria = cboFiltroCategoria.SelectedItem?.ToString() ?? "Todas";

                // Busca filtrada no grid e todos os produtos para os KPIs globais
                _produtosVisiveis = _produtoDAO.Listar(termo, categoria);
                List<Produto> todosProdutos = string.IsNullOrEmpty(termo) && categoria == "Todas"
                    ? _produtosVisiveis
                    : _produtoDAO.Listar();

                dgvProdutos.Rows.Clear();
                foreach (Produto item in _produtosVisiveis)
                {
                    dgvProdutos.Rows.Add(
                        item.Codigo,
                        item.Nome,
                        item.Categoria,
                        item.Unidade,
                        item.PrecoCusto,
                        item.PrecoVenda,
                        $"{item.MargemPercentual:N1}%",
                        item.QuantidadeEstoque,
                        item.EstoqueMinimo,
                        "+1",
                        "-1",
                        "✎",
                        item.Id,
                        item.Descricao ?? string.Empty
                    );
                }

                // Atualiza o próximo código automático e os 4 cartões KPI com os dados reais do MySQL
                _proximoCodigo = CalcularProximoCodigo(todosProdutos);
                int totalItens = todosProdutos.Count;
                int abaixoMinimo = todosProdutos.Count(i => i.EstoqueBaixo);
                decimal margemMedia = totalItens == 0 ? 0m : todosProdutos.Average(i => i.MargemPercentual);
                decimal estoqueTotalValor = todosProdutos.Sum(i => i.PrecoCusto * i.QuantidadeEstoque);

                lblKpiTotalValor.Text = totalItens.ToString();
                lblKpiBaixoValor.Text = abaixoMinimo.ToString();
                lblKpiMargemValor.Text = $"{margemMedia:N1}%";
                lblKpiEstoqueTotalValor.Text = $"R$ {estoqueTotalValor:N2}";

                AtualizarStatusConexao(true, totalItens);
                dgvProdutos.ClearSelection();
                if (_idSelecionado == null && string.IsNullOrWhiteSpace(txtCodigo.Text))
                {
                    txtCodigo.Text = _proximoCodigo;
                }
            }
            catch (MySqlException ex)
            {
                AtualizarStatusConexao(false, 0, ex.Message);
                if (mostrarErro)
                {
                    MessageBox.Show(
                        $"Não foi possível conectar ao MySQL:\n{ex.Message}\n\nConfira se executou o Banco_de_Dados.sql e ajustou a senha em ConexaoBD.cs.",
                        "Erro de Banco de Dados",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void DgvProdutos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProdutos.Rows.Count) return;

            DataGridViewRow row = dgvProdutos.Rows[e.RowIndex];
            if (row.Cells["colEstoque"].Value == null || row.Cells["colEstoqueMinimo"].Value == null) return;

            int estoque = Convert.ToInt32(row.Cells["colEstoque"].Value);
            int minimo = Convert.ToInt32(row.Cells["colEstoqueMinimo"].Value);

            if (estoque <= minimo)
            {
                row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FEF2F2");
                row.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#B91C1C");
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#1F2937");
            }
        }

        private void DgvProdutos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvProdutos.Columns[e.ColumnIndex].Name;
            if (colName == "colMais" || colName == "colMenos" || colName == "colAcaoEditar") return;

            int id = Convert.ToInt32(dgvProdutos.Rows[e.RowIndex].Cells["colId"].Value);
            Produto? item = _produtosVisiveis.FirstOrDefault(i => i.Id == id);
            if (item != null) CarregarProdutoNoFormulario(item);
        }

        private void DgvProdutos_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string colName = dgvProdutos.Columns[e.ColumnIndex].Name;
            if (colName != "colMais" && colName != "colMenos" && colName != "colAcaoEditar") return;

            int id = Convert.ToInt32(dgvProdutos.Rows[e.RowIndex].Cells["colId"].Value);
            Produto? item = _produtosVisiveis.FirstOrDefault(i => i.Id == id);
            if (item == null) return;

            if (colName == "colMais" || colName == "colMenos")
            {
                int novaQtd = colName == "colMais"
                    ? item.QuantidadeEstoque + 1
                    : Math.Max(0, item.QuantidadeEstoque - 1);

                try
                {
                    _produtoDAO.AtualizarEstoque(item.Id, novaQtd);
                    CarregarProdutosDoBanco();
                    if (_idSelecionado == item.Id)
                    {
                        item.QuantidadeEstoque = novaQtd;
                        CarregarProdutoNoFormulario(item);
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Erro ao atualizar estoque:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (colName == "colAcaoEditar")
            {
                CarregarProdutoNoFormulario(item);
                txtNome.Focus();
            }
        }

        private void CarregarProdutoNoFormulario(Produto item)
        {
            _idSelecionado = item.Id;
            lblSubtituloCadastro.Text = $"Código: {item.Codigo} • {item.Nome}";
            txtCodigo.Text = item.Codigo;
            txtNome.Text = item.Nome;
            txtDescricao.Text = item.Descricao ?? string.Empty;
            cboCategoria.SelectedItem = item.Categoria;
            cboUnidade.SelectedItem = item.Unidade;
            txtPrecoCusto.Text = item.PrecoCusto.ToString("N2");
            txtPrecoVenda.Text = item.PrecoVenda.ToString("N2");
            numEstoque.Value = item.QuantidadeEstoque;
            numEstoqueMinimo.Value = item.EstoqueMinimo;
            AtualizarMargemEAlertaFormulario();
        }

        private static string CalcularProximoCodigo(IEnumerable<Produto> produtos)
        {
            int maior = 0;
            foreach (Produto p in produtos)
            {
                if (int.TryParse(p.Codigo.Trim(), out int num) && num > maior)
                {
                    maior = num;
                }
            }
            return (maior + 1).ToString("D3");
        }

        private void Codigo_Enter(object? sender, EventArgs e)
        {
            txtCodigo.SelectAll();
            _selecionarCodigoAoClicar = true;
        }

        private void Codigo_MouseUp(object? sender, MouseEventArgs e)
        {
            if (_selecionarCodigoAoClicar)
            {
                _selecionarCodigoAoClicar = false;
                if (txtCodigo.SelectionLength == 0) txtCodigo.SelectAll();
            }
        }

        private void TxtCodigo_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            txtCodigo.Text = txtCodigo.Text.Trim();
            txtNome.Focus();
        }

        private void TxtPesquisa_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            string termo = txtPesquisa.Text.Trim();
            if (string.IsNullOrEmpty(termo)) return;

            Produto? encontrado = _produtosVisiveis.FirstOrDefault(
                p => string.Equals(p.Codigo.Trim(), termo, StringComparison.OrdinalIgnoreCase));

            if (encontrado == null && _produtosVisiveis.Count == 1)
            {
                encontrado = _produtosVisiveis[0];
            }

            if (encontrado != null)
            {
                CarregarProdutoNoFormulario(encontrado);
                txtPesquisa.SelectAll();
            }
        }

        private void Preco_Enter(object? sender, EventArgs e)
        {
            if (sender is TextBox tb)
            {
                tb.SelectAll();
                _selecionarPrecoAoClicar = true;
            }
        }

        private void Preco_MouseUp(object? sender, MouseEventArgs e)
        {
            if (_selecionarPrecoAoClicar && sender is TextBox tb)
            {
                _selecionarPrecoAoClicar = false;
                if (tb.SelectionLength == 0) tb.SelectAll();
            }
        }

        private void Preco_TextChanged(object? sender, EventArgs e)
        {
            if (_formatandoPreco || sender is not TextBox tb) return;

            _formatandoPreco = true;
            try
            {
                string digitos = new string(tb.Text.Where(char.IsDigit).ToArray());
                if (digitos.Length > 11) digitos = digitos.Substring(0, 11);

                decimal valor = string.IsNullOrEmpty(digitos)
                    ? 0m
                    : decimal.Parse(digitos, CultureInfo.InvariantCulture) / 100m;

                string formatado = valor.ToString("N2", CultureInfo.GetCultureInfo("pt-BR"));
                if (tb.Text != formatado)
                {
                    tb.Text = formatado;
                }
                tb.SelectionStart = tb.Text.Length;
            }
            finally
            {
                _formatandoPreco = false;
            }

            AtualizarMargemEAlertaFormulario();
        }

        private void Precos_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\b' || char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void AtualizarMargemEAlertaFormulario()
        {
            CultureInfo ptBr = CultureInfo.GetCultureInfo("pt-BR");
            decimal.TryParse(txtPrecoCusto.Text.Trim(), NumberStyles.Number, ptBr, out decimal custo);
            decimal.TryParse(txtPrecoVenda.Text.Trim(), NumberStyles.Number, ptBr, out decimal venda);

            decimal margem = venda <= 0 ? 0m : Math.Round((venda - custo) / venda * 100m, 1);
            lblMargem.Text = $"{margem:N1}%";

            if (margem < 0)
            {
                lblMargem.BackColor = ColorTranslator.FromHtml("#FEE2E2");
                lblMargem.ForeColor = ColorTranslator.FromHtml("#DC2626");
            }
            else
            {
                lblMargem.BackColor = ColorTranslator.FromHtml("#DCFCE7");
                lblMargem.ForeColor = ColorTranslator.FromHtml("#15803D");
            }

            if (numEstoque.Value <= numEstoqueMinimo.Value)
            {
                lblAlertaEstoqueItem.Text = $"Mínimo {(int)numEstoqueMinimo.Value} unidades";
                lblAlertaEstoqueItem.Visible = true;
            }
            else
            {
                lblAlertaEstoqueItem.Visible = false;
            }
        }

        private void LimparFormulario()
        {
            _idSelecionado = null;
            lblSubtituloCadastro.Text = "Novo cadastro";
            txtCodigo.Text = _proximoCodigo;
            txtNome.Clear();
            txtDescricao.Clear();
            cboCategoria.SelectedIndex = -1;
            cboUnidade.SelectedIndex = -1;
            txtPrecoCusto.Text = "0,00";
            txtPrecoVenda.Text = "0,00";
            numEstoque.Value = 0;
            numEstoqueMinimo.Value = 5;
            dgvProdutos.ClearSelection();
            AtualizarMargemEAlertaFormulario();
            txtNome.Focus();
        }

        private Produto? ValidarEMontarProduto()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Informe o código do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
                return null;
            }
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return null;
            }
            if (cboCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione uma categoria.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboCategoria.Focus();
                return null;
            }
            if (cboUnidade.SelectedIndex < 0)
            {
                MessageBox.Show("Selecione uma unidade de medida.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboUnidade.Focus();
                return null;
            }

            CultureInfo ptBr = CultureInfo.GetCultureInfo("pt-BR");
            if (!decimal.TryParse(txtPrecoCusto.Text.Trim(), NumberStyles.Number, ptBr, out decimal custo) || custo < 0)
            {
                MessageBox.Show("Informe um preço de custo válido (maior ou igual a zero).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecoCusto.Focus();
                return null;
            }
            if (!decimal.TryParse(txtPrecoVenda.Text.Trim(), NumberStyles.Number, ptBr, out decimal venda) || venda <= 0)
            {
                MessageBox.Show("O preço de venda deve ser maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecoVenda.Focus();
                return null;
            }

            // RN05: Preço de venda não pode ser menor que o preço de custo
            if (venda < custo)
            {
                MessageBox.Show(
                    "O preço de venda não pode ser menor que o preço de custo (margem negativa).",
                    "Validação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPrecoVenda.Focus();
                return null;
            }

            return new Produto
            {
                Id = _idSelecionado ?? 0,
                Codigo = txtCodigo.Text.Trim(),
                Nome = txtNome.Text.Trim(),
                Descricao = string.IsNullOrWhiteSpace(txtDescricao.Text) ? null : txtDescricao.Text.Trim(),
                Categoria = cboCategoria.SelectedItem?.ToString() ?? string.Empty,
                Unidade = cboUnidade.SelectedItem?.ToString() ?? "UN",
                PrecoCusto = custo,
                PrecoVenda = venda,
                QuantidadeEstoque = (int)numEstoque.Value,
                EstoqueMinimo = (int)numEstoqueMinimo.Value
            };
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            Produto? produto = ValidarEMontarProduto();
            if (produto == null) return;

            try
            {
                _produtoDAO.Inserir(produto);
                MessageBox.Show("Produto cadastrado com sucesso!", "TechStock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarProdutosDoBanco();
                LimparFormulario();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe um produto com este código.", "Código Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erro ao salvar produto:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == null)
            {
                MessageBox.Show("Selecione um produto na tabela para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Produto? produto = ValidarEMontarProduto();
            if (produto == null) return;

            try
            {
                _produtoDAO.Atualizar(produto);
                MessageBox.Show("Produto atualizado com sucesso!", "TechStock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarProdutosDoBanco();
                LimparFormulario();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe um produto com este código.", "Código Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigo.Focus();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erro ao atualizar produto:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == null)
            {
                MessageBox.Show("Selecione um produto na tabela para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"Deseja realmente excluir \"{txtNome.Text}\"?", "Confirmar Exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                _produtoDAO.Excluir(_idSelecionado.Value);
                MessageBox.Show("Produto excluído com sucesso!", "TechStock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarProdutosDoBanco();
                LimparFormulario();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erro ao excluir produto:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            using SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Arquivo CSV (*.csv)|*.csv",
                FileName = "techstock_produtos.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Codigo;Nome;Categoria;Unidade;Custo;Venda;Estoque;EstoqueMinimo");
            foreach (Produto i in _produtosVisiveis)
            {
                sb.AppendLine($"{i.Codigo};{i.Nome};{i.Categoria};{i.Unidade};{i.PrecoCusto:N2};{i.PrecoVenda:N2};{i.QuantidadeEstoque};{i.EstoqueMinimo}");
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Lista exportada com sucesso!", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}