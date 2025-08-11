using BottleStoreCaixa.Conexao;
using BottleStoreCaixa.Model;
using MySql.Data.MySqlClient;
using SistemaBottleStore.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace BottleStoreCaixa.Dao
{
    public class VendaDao
    {
        /// <summary>
        /// Insere a venda, seus itens e atualiza o estoque. Retorna o ID da venda inserida, ou -1 em caso de erro.
        /// </summary>
        public int Inserir(Venda venda)
        {
            using var conn = MySqlConnectionFactory.GetConnection();
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                // Inserir venda
                string sqlVenda = "INSERT INTO venda (data_venda, total) VALUES (@data, @total)";
                using var cmdVenda = new MySqlCommand(sqlVenda, conn, transaction);
                cmdVenda.Parameters.AddWithValue("@data", venda.DataVenda);
                cmdVenda.Parameters.AddWithValue("@total", venda.Total);
                cmdVenda.ExecuteNonQuery();

                // Pega ID gerado da venda
                int vendaId = (int)cmdVenda.LastInsertedId;

                // Inserir itens da venda e atualizar estoque
                string sqlItem = "INSERT INTO item_venda (venda_id, produto_id, quantidade, subtotal) VALUES (@vendaId, @produtoId, @quantidade, @subtotal)";
                string sqlEstoque = "UPDATE produto SET estoque = estoque - @quantidade WHERE id = @produtoId";

                foreach (var item in venda.Itens)
                {
                    using var cmdItem = new MySqlCommand(sqlItem, conn, transaction);
                    cmdItem.Parameters.AddWithValue("@vendaId", vendaId);
                    cmdItem.Parameters.AddWithValue("@produtoId", item.ProdutoId);
                    cmdItem.Parameters.AddWithValue("@quantidade", item.Quantidade);
                    cmdItem.Parameters.AddWithValue("@subtotal", item.Subtotal);
                    cmdItem.ExecuteNonQuery();

                    using var cmdEstoque = new MySqlCommand(sqlEstoque, conn, transaction);
                    cmdEstoque.Parameters.AddWithValue("@quantidade", item.Quantidade);
                    cmdEstoque.Parameters.AddWithValue("@produtoId", item.ProdutoId);
                    cmdEstoque.ExecuteNonQuery();
                }

                transaction.Commit();
                return vendaId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao registrar venda: {ex.Message}");
                transaction.Rollback();
                return -1;
            }
        }

        /// <summary>
        /// Lista todas as vendas e seus itens com dados completos.
        /// </summary>
        public List<Venda> ListarTodas()
        {
            var vendas = new List<Venda>();

            using var conn = MySqlConnectionFactory.GetConnection();
            conn.Open();

            // Busca vendas ordenadas por data decrescente
            string sqlVendas = "SELECT * FROM venda ORDER BY data_venda DESC";
            using var cmdVendas = new MySqlCommand(sqlVendas, conn);
            using var readerVendas = cmdVendas.ExecuteReader();

            while (readerVendas.Read())
            {
                var venda = new Venda
                {
                    Id = readerVendas.GetInt32("id"),
                    DataVenda = readerVendas.GetDateTime("data_venda"),
                    Total = readerVendas.GetDecimal("total"),
                    Itens = new List<ItemVenda>()
                };
                vendas.Add(venda);
            }
            readerVendas.Close();

            // Busca itens para cada venda, incluindo dados do produto
            string sqlItens = @"
                SELECT iv.*, p.nome, p.preco 
                FROM item_venda iv
                INNER JOIN produto p ON iv.produto_id = p.id
                WHERE iv.venda_id = @vendaId";

            foreach (var venda in vendas)
            {
                using var cmdItens = new MySqlCommand(sqlItens, conn);
                cmdItens.Parameters.AddWithValue("@vendaId", venda.Id);

                using var readerItens = cmdItens.ExecuteReader();
                while (readerItens.Read())
                {
                    var item = new ItemVenda
                    {
                        Id = readerItens.GetInt32("id"),
                        VendaId = venda.Id,
                        ProdutoId = readerItens.GetInt32("produto_id"),
                        Quantidade = readerItens.GetInt32("quantidade"),
                        Subtotal = readerItens.GetDecimal("subtotal"),
                        Produto = new Produto
                        {
                            Id = readerItens.GetInt32("produto_id"),
                            Nome = readerItens.GetString("nome"),
                            Preco = readerItens.GetDecimal("preco")
                        }
                    };
                    venda.Itens.Add(item);
                }
                readerItens.Close();
            }

            return vendas;
        }
    }
}
