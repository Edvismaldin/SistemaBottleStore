using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using SistemaBottleStore.Model;

namespace BottleStoreCaixa.Model
{
    public class Venda
    {
        public int Id { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal Total { get; set; }

        public List<ItemVenda> Itens { get; set; } = new List<ItemVenda>();
    }

    public class ItemVenda
    {
        public int ProdutoId { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public object? VendaId { get; internal set; }
        public object? Subtotal { get; internal set; }
        public Produto? Produto { get; internal set; }
        public int Id { get; internal set; }
    }
}
