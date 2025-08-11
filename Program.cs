using BottleStoreCaixa.Dao;
using BottleStoreCaixa.Model;
using BottleStoreCaixa.Services;
using BottleStoreCaixa.Utils;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        LoginService loginService = new LoginService();

        Console.WriteLine("=== SISTEMA DE CAIXA - BOTTLE STORE ===");
        Usuario? usuario = null;

        while (usuario == null)
        {
            Console.Write("Login: ");
            string login = Console.ReadLine() ?? string.Empty;

            Console.Write("Senha: ");
            string senha = Console.ReadLine() ?? string.Empty;

            try
            {
                usuario = loginService.FazerLogin(login, senha);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Login ou senha inválidos. Tente novamente.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }

            Console.WriteLine(); // Espaço para melhor leitura
        }

        Console.WriteLine($"Bem vindo, {usuario.Nome} ({usuario.Perfil})");

        // Só roda o teste automático se for Administrador (cuida nulo e espaços)
        if (!string.IsNullOrEmpty(usuario.Perfil) &&
            usuario.Perfil.Trim().Equals("Administrador", StringComparison.OrdinalIgnoreCase))
        {
            RegistrarVendaAutomatica();
        }
        else
        {
            Console.WriteLine("Teste automático de venda ignorado para usuários não administradores.");
        }

        // Continua fluxo normal
        Menu.Mostrar(usuario);
    }

    static void RegistrarVendaAutomatica()
    {
        Console.WriteLine("\n=== REGISTRO DE VENDA AUTOMATICA ===");

        var produtoDao = new ProdutoDao();
        var vendaDao = new VendaDao();

        var produtos = produtoDao.Listar();
        if (produtos.Count < 2)
        {
            Console.WriteLine("⚠ É necessário ter pelo menos 2 produtos cadastrados no banco para o teste.");
            return;
        }

        var venda = new Venda
        {
            DataVenda = DateTime.Now,
            Total = 0,
            Itens = new List<ItemVenda>()
        };

        // Primeiro produto
        var p1 = produtos[0];
        venda.Itens.Add(new ItemVenda
        {
            ProdutoId = p1.Id,
            Quantidade = 2,
            Subtotal = p1.Preco * 2,
            Produto = p1
        });
        venda.Total += p1.Preco * 2;

        // Segundo produto
        var p2 = produtos[1];
        venda.Itens.Add(new ItemVenda
        {
            ProdutoId = p2.Id,
            Quantidade = 1,
            Subtotal = p2.Preco * 1,
            Produto = p2
        });
        venda.Total += p2.Preco * 1;

        try
        {
            // Insere a venda, itens e atualiza estoque tudo em um método
            int vendaId = vendaDao.Inserir(venda);

            if (vendaId > 0)
            {
                Console.WriteLine($"✅ Venda automática registrada com sucesso. Total: {venda.Total:C}");
            }
            else
            {
                Console.WriteLine("❌ Erro ao registrar venda automática (ID inválido).");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro ao registrar venda automática: {ex.Message}");
        }
    }
}
