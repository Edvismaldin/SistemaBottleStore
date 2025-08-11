using BottleStoreCaixa.Conexao;
using MySql.Data.MySqlClient;
using SistemaBottleStore.Model;

namespace BottleStoreCaixa.Dao
{
    public class ProdutoDao
    {
        public void Adicionar(Produto produto)
        {
            using var conn = MySqlConnectionFactory.GetConnection();
            conn.Open();

            string sql = "INSERT INTO produto (nome, preco, estoque) VALUES (@nome, @preco, @estoque)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", produto.Nome);
            cmd.Parameters.AddWithValue("@preco", produto.Preco);
            cmd.Parameters.AddWithValue("@estoque", produto.Estoque);
            cmd.ExecuteNonQuery();
        }

        public List<Produto> Listar()
        {
            var lista = new List<Produto>();
            using var conn = MySqlConnectionFactory.GetConnection();
            conn.Open();

            string sql = "SELECT * FROM produto";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Produto
                {
                    Id = reader.GetInt32("id"),
                    Nome = reader.GetString("nome"),
                    Preco = reader.GetDecimal("preco"),
                    Estoque = reader.GetInt32("estoque")
                });
            }
            return lista;
        }

        public void AtualizarEstoque(int produtoId, int quantidadeVendida)
        {
            using var conn = MySqlConnectionFactory.GetConnection();
            conn.Open();

            string sql = "UPDATE produto SET estoque = estoque - @quantidade WHERE id = @produtoId AND estoque >= @quantidade";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@quantidade", quantidadeVendida);
            cmd.Parameters.AddWithValue("@produtoId", produtoId);

            int linhasAfetadas = cmd.ExecuteNonQuery();

            if (linhasAfetadas == 0)
            {
                throw new Exception("Estoque insuficiente para o produto.");
            }
        }

    }
}
