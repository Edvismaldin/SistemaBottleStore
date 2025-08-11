using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BottleStoreCaixa.Conexao;
using BottleStoreCaixa.Model;
using MySql.Data.MySqlClient;

namespace BottleStoreCaixa.Dao
{
    public class ItemVendaDao
    {
        // Inserir dentro de uma conexão e transação já abertas
        public int Inserir(ItemVenda item, MySqlConnection conn, MySqlTransaction transaction)
        {
            string sql = "INSERT INTO item_venda (venda_id, produto_id, quantidade, subtotal) VALUES (@vendaId, @produtoId, @quantidade, @subtotal)";
            using var cmd = new MySqlCommand(sql, conn, transaction);
            cmd.Parameters.AddWithValue("@vendaId", item.VendaId);
            cmd.Parameters.AddWithValue("@produtoId", item.ProdutoId);
            cmd.Parameters.AddWithValue("@quantidade", item.Quantidade);
            cmd.Parameters.AddWithValue("@subtotal", item.Subtotal);

            cmd.ExecuteNonQuery();
            return (int)cmd.LastInsertedId;
        }

        internal void Inserir(ItemVenda item)
        {
            throw new NotImplementedException();
        }
    }
}