using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using TechStock.Models;

namespace TechStock.DAO
{
    public class ProdutoDAO
    {
        public void Inserir(Produto produto)
        {
            const string sql = @"
                INSERT INTO produtos
                    (codigo, nome, descricao, categoria, unidade, preco_custo, preco_venda, quantidade_estoque, estoque_minimo)
                VALUES
                    (@codigo, @nome, @descricao, @categoria, @unidade, @preco_custo, @preco_venda, @quantidade_estoque, @estoque_minimo);";

            using MySqlConnection conn = ConexaoBD.ObterConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@codigo", produto.Codigo.Trim());
            cmd.Parameters.AddWithValue("@nome", produto.Nome.Trim());
            cmd.Parameters.AddWithValue("@descricao",
                string.IsNullOrWhiteSpace(produto.Descricao) ? DBNull.Value : produto.Descricao.Trim());
            cmd.Parameters.AddWithValue("@categoria", produto.Categoria);
            cmd.Parameters.AddWithValue("@unidade", produto.Unidade);
            cmd.Parameters.AddWithValue("@preco_custo", produto.PrecoCusto);
            cmd.Parameters.AddWithValue("@preco_venda", produto.PrecoVenda);
            cmd.Parameters.AddWithValue("@quantidade_estoque", produto.QuantidadeEstoque);
            cmd.Parameters.AddWithValue("@estoque_minimo", produto.EstoqueMinimo);

            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Produto produto)
        {
            const string sql = @"
                UPDATE produtos
                   SET codigo             = @codigo,
                       nome               = @nome,
                       descricao          = @descricao,
                       categoria          = @categoria,
                       unidade            = @unidade,
                       preco_custo        = @preco_custo,
                       preco_venda        = @preco_venda,
                       quantidade_estoque = @quantidade_estoque,
                       estoque_minimo     = @estoque_minimo
                 WHERE id = @id;";

            using MySqlConnection conn = ConexaoBD.ObterConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", produto.Id);
            cmd.Parameters.AddWithValue("@codigo", produto.Codigo.Trim());
            cmd.Parameters.AddWithValue("@nome", produto.Nome.Trim());
            cmd.Parameters.AddWithValue("@descricao",
                string.IsNullOrWhiteSpace(produto.Descricao) ? DBNull.Value : produto.Descricao.Trim());
            cmd.Parameters.AddWithValue("@categoria", produto.Categoria);
            cmd.Parameters.AddWithValue("@unidade", produto.Unidade);
            cmd.Parameters.AddWithValue("@preco_custo", produto.PrecoCusto);
            cmd.Parameters.AddWithValue("@preco_venda", produto.PrecoVenda);
            cmd.Parameters.AddWithValue("@quantidade_estoque", produto.QuantidadeEstoque);
            cmd.Parameters.AddWithValue("@estoque_minimo", produto.EstoqueMinimo);

            cmd.ExecuteNonQuery();
        }

        public void AtualizarEstoque(int id, int novaQuantidade)
        {
            const string sql = "UPDATE produtos SET quantidade_estoque = @qtd WHERE id = @id;";

            using MySqlConnection conn = ConexaoBD.ObterConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@qtd", Math.Max(0, novaQuantidade));

            cmd.ExecuteNonQuery();
        }

        public void Excluir(int id)
        {
            const string sql = "DELETE FROM produtos WHERE id = @id;";

            using MySqlConnection conn = ConexaoBD.ObterConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public List<Produto> Listar(string termo = "", string categoria = "Todas")
        {
            const string sql = @"
                SELECT id, codigo, nome, descricao, categoria, unidade,
                       preco_custo, preco_venda, quantidade_estoque, estoque_minimo
                  FROM produtos
                 WHERE (@termo = '' OR nome LIKE @likeTermo OR codigo LIKE @likeTermo)
                   AND (@categoria = 'Todas' OR categoria = @categoria)
                 ORDER BY codigo ASC;";

            List<Produto> lista = new List<Produto>();
            string termoLimpo = termo.Trim();
            string catLimpa = string.IsNullOrWhiteSpace(categoria) ? "Todas" : categoria.Trim();

            using MySqlConnection conn = ConexaoBD.ObterConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@termo", termoLimpo);
            cmd.Parameters.AddWithValue("@likeTermo", $"%{termoLimpo}%");
            cmd.Parameters.AddWithValue("@categoria", catLimpa);

            using MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Produto
                {
                    Id = Convert.ToInt32(reader["id"]),
                    Codigo = reader["codigo"].ToString() ?? string.Empty,
                    Nome = reader["nome"].ToString() ?? string.Empty,
                    Descricao = reader["descricao"] == DBNull.Value ? null : reader["descricao"].ToString(),
                    Categoria = reader["categoria"].ToString() ?? string.Empty,
                    Unidade = reader["unidade"].ToString() ?? "UN",
                    PrecoCusto = Convert.ToDecimal(reader["preco_custo"]),
                    PrecoVenda = Convert.ToDecimal(reader["preco_venda"]),
                    QuantidadeEstoque = Convert.ToInt32(reader["quantidade_estoque"]),
                    EstoqueMinimo = Convert.ToInt32(reader["estoque_minimo"])
                });
            }

            return lista;
        }

        public string GerarProximoCodigo()
        {
            const string sql = "SELECT codigo FROM produtos;";
            int maior = 0;

            using MySqlConnection conn = ConexaoBD.ObterConexao();
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            using MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string cod = reader["codigo"].ToString()?.Trim() ?? string.Empty;
                if (int.TryParse(cod, out int numero) && numero > maior)
                {
                    maior = numero;
                }
            }

            return (maior + 1).ToString("D3");
        }
    }
}