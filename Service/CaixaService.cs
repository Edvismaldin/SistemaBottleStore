using System;
using System.Collections.Generic;
using BottleStoreCaixa.Dao;
using BottleStoreCaixa.Model;

namespace BottleStoreCaixa.Services
{
    public class CaixaService
    {
        private ProdutoDao produtoDao = new ProdutoDao();
        private VendaDao vendaDao = new VendaDao(); // Já faz tudo

        public bool RegistrarVenda()
        {
            Venda venda = new Venda
            {
                DataVenda = DateTime.Now,
                Total = 0,
                Itens = new List<ItemVenda>()
            };

            Console.WriteLine("Registrar Venda (digite 0 para finalizar)");

            while (true)
            {
                Console.Write("ID do Produto: ");
                string entrada = Console.ReadLine();

                if (entrada == "0") break;

                if (!int.TryParse(entrada, out int produtoId))
                {
                    Console.WriteLine("ID inválido. Digite um número válido.");
                    continue;
                }

                var produto = produtoDao.Listar().Find(p => p.Id == produtoId);

                if (produto == null)
                {
                    Console.WriteLine("Produto não encontrado.");
                    continue;
                }

                int quantidade;
                Console.Write($"Quantidade (estoque atual: {produto.Estoque}): ");
                while (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0)
                {
                    Console.WriteLine("Quantidade inválida. Digite um valor inteiro maior que zero.");
                    Console.Write($"Quantidade (estoque atual: {produto.Estoque}): ");
                }

                if (produto.Estoque < quantidade)
                {
                    Console.WriteLine("Estoque insuficiente.");
                    continue;
                }

                decimal subtotal = produto.Preco * quantidade;

                ItemVenda item = new ItemVenda
                {
                    ProdutoId = produto.Id,
                    Quantidade = quantidade,
                    Subtotal = subtotal,
                    Produto = produto
                };

                venda.Itens.Add(item);
                venda.Total += subtotal;

                Console.WriteLine($"Produto {produto.Nome} adicionado - Subtotal: {subtotal:C}");
            }

            if (venda.Itens.Count == 0)
            {
                Console.WriteLine("Nenhum produto selecionado. Venda cancelada.");
                return false;
            }

            try
            {
                // Agora o Inserir retorna o ID da venda (int)
                int vendaId = vendaDao.Inserir(venda);

                if (vendaId > 0)
                {
                    Console.WriteLine($"Venda finalizada. Total: {venda.Total:C}");
                    return true;
                }
                else
                {
                    Console.WriteLine("Erro ao registrar a venda.");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao finalizar venda: {ex.Message}");
                return false;
            }
        }
    }
}