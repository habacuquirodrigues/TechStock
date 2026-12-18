using System;
using MySql.Data.MySqlClient;

namespace TechStock
{
    public static class ConexaoBD
    {
        private static readonly string StringConexao =
            Environment.GetEnvironmentVariable("TECHSTOCK_CONNECTION_STRING")
            ?? "Server=127.0.0.1;Port=3306;Database=banco_produtos;Uid=root;Pwd=;SslMode=Disabled;Charset=utf8mb4;";

        public static MySqlConnection ObterConexao()
        {
            MySqlConnection conexao = new MySqlConnection(StringConexao);
            conexao.Open();
            return conexao;
        }
    }
}