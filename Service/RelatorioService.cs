using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BottleStoreCaixa.Dao;
using System;

namespace BottleStoreCaixa.Services
{
    public class RelatorioService
    {
        private VendaDao vendaDao = new VendaDao();

        public void MostrarRelatorioVendas()
        {
            var vendas = vendaDao.ListarTodas();

            Console.WriteLine("=== RELATÓRIO DE VENDAS ===");
            foreach (var venda in vendas)
            {
                Console.WriteLine($"Venda #{venda.Id} - Data: {venda.DataVenda} - Total: {venda.Total:C}");
                Console.WriteLine("Itens:");
                foreach (var item in venda.Itens)
                {
                    Console.WriteLine($"  {item.Produto.Nome} - Qtde: {item.Quantidade} - Subtotal: {item.Subtotal:C}");
                }
                Console.WriteLine(new string('-', 30));
            }
        }
    }
}

