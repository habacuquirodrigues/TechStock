using System;

namespace TechStock.Models
{
    /// <summary>
    /// Modelo que representa um registro da tabela 'produtos' no banco MySQL.
    /// </summary>
    public class Produto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Unidade { get; set; } = "UN";
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public int QuantidadeEstoque { get; set; }
        public int EstoqueMinimo { get; set; } = 5;

        /// <summary>Indica se o produto está com estoque baixo (RN07).</summary>
        public bool EstoqueBaixo => QuantidadeEstoque <= EstoqueMinimo;

        /// <summary>Calcula a margem percentual conforme RN08: (venda - custo) / venda * 100.</summary>
        public decimal MargemPercentual =>
            PrecoVenda <= 0 ? 0m : Math.Round((PrecoVenda - PrecoCusto) / PrecoVenda * 100m, 1);
    }
}
