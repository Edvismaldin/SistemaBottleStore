using BottleStoreCaixa.Dao;
using BottleStoreCaixa.Model;
using BottleStoreCaixa.Services;
using SistemaBottleStore.Model;
using System;

namespace BottleStoreCaixa.Utils
{
    public static class Menu
    {
        // Supondo que você tenha um usuário logado para verificar o perfil
        private static Usuario? usuarioLogado;

        public static void Mostrar(Usuario usuario)
        {
            usuarioLogado = usuario;

            ProdutoDao produtoDao = new ProdutoDao();

            while (true)
            {
                Console.WriteLine("=== SISTEMA DE CAIXA - BOTTLE STORE ===");
                Console.WriteLine("1 - Cadastrar Produto");
                Console.WriteLine("2 - Listar Produtos");
                Console.WriteLine("3 - Registrar Venda");
                Console.WriteLine("4 - Relatório de Vendas");
                Console.WriteLine("5 - Cadastrar Usuário");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");

                string opcao = Console.ReadLine();
                switch (opcao)
                    
                {
                    case "1":
                        Produto p = new Produto();
                        Console.Write("Nome: ");
                        p.Nome = Console.ReadLine();

                        Console.Write("Preço: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal preco))
                        {
                            Console.WriteLine("Preço inválido!");
                            break;
                        }
                        p.Preco = preco;

                        Console.Write("Estoque: ");
                        if (!int.TryParse(Console.ReadLine(), out int estoque))
                        {
                            Console.WriteLine("Estoque inválido!");
                            break;
                        }
                        p.Estoque = estoque;

                        produtoDao.Adicionar(p);
                        Console.WriteLine("Produto cadastrado com sucesso!");
                        break;

                    case "2":
                        var produtos = produtoDao.Listar();
                        Console.WriteLine("=== Lista de Produtos ===");
                        foreach (var prod in produtos)
                        {
                            Console.WriteLine($"{prod.Id} - {prod.Nome} - {prod.Preco:C} - Estoque: {prod.Estoque}");
                        }
                        break;

                    case "3":
                        CaixaService caixa = new CaixaService();
                        bool sucesso = caixa.RegistrarVenda();
                        if (sucesso)
                            Console.WriteLine("Venda registrada com sucesso!");
                        else
                            Console.WriteLine("Falha ao registrar venda.");
                        break;

                    case "4":
                        RelatorioService relatorio = new RelatorioService();
                        relatorio.MostrarRelatorioVendas();
                        break;

                    case "5":
                        if (usuarioLogado != null && usuarioLogado.Perfil == "Administrador")
                        {
                            try
                            {
                                Usuario novoUsuario = new Usuario();
                                Console.Write("Nome: ");
                                novoUsuario.Nome = Console.ReadLine();
                                Console.Write("Login: ");
                                novoUsuario.Login = Console.ReadLine();
                                Console.Write("Senha: ");
                                string senha = Console.ReadLine();
                                novoUsuario.Senha = SecurityService.HashSenha(senha);

                                Console.Write("Perfil (Administrador/Funcionario): ");
                                string perfilInput = Console.ReadLine();
                                if (perfilInput.Equals("Administrador", StringComparison.OrdinalIgnoreCase))
                                    novoUsuario.Perfil = "Administrador";
                                else if (perfilInput.Equals("Funcionario", StringComparison.OrdinalIgnoreCase))
                                    novoUsuario.Perfil = "Funcionario";
                                else
                                {
                                    Console.WriteLine("Perfil inválido! Use 'Administrador' ou 'Funcionario'.");
                                    break;
                                }

                                UsuarioDao usuarioDao = new UsuarioDao();

                                bool inserido = usuarioDao.Adicionar(novoUsuario);

                                if (inserido)
                                    Console.WriteLine("Usuário criado com sucesso!");
                                else
                                    Console.WriteLine("Falha ao criar usuário.");
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Erro ao criar usuário: {ex.Message}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Acesso negado: apenas Administrador pode cadastrar usuários.");
                        }
                        break;


                    case "0":
                        return;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        internal static void Mostrar()
        {
            throw new NotImplementedException();
        }
    }
}
