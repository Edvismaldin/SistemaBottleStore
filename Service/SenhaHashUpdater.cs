using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBottleStore.Service
{
    public static class SenhaHashUpdater
    {
        private static string connectionString = "Server=localhost;Database=bottledb;Uid=root;Pwd=edvis0203;";

        public static void AtualizarSenhasParaHash()
        {
            try
            {
                using var conn = new MySqlConnection(connectionString);
                conn.Open();

                string selectSql = "SELECT id, senha FROM usuario WHERE ativo = 1";
                using var selectCmd = new MySqlCommand(selectSql, conn);

                using var reader = selectCmd.ExecuteReader();

                var usuarios = new List<(int id, string senha)>();

                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string senha = reader.GetString("senha");
                    usuarios.Add((id, senha));
                }
                reader.Close();

                foreach (var usuario in usuarios)
                {
                    if (usuario.senha.Length != 64) // não está hashada (SHA-256 = 64 hex)
                    {
                        string senhaHash = HashSenha(usuario.senha);

                        string updateSql = "UPDATE usuario SET senha = @senha WHERE id = @id";
                        using var updateCmd = new MySqlCommand(updateSql, conn);
                        updateCmd.Parameters.AddWithValue("@senha", senhaHash);
                        updateCmd.Parameters.AddWithValue("@id", usuario.id);

                        int linhasAfetadas = updateCmd.ExecuteNonQuery();

                        Console.WriteLine($"Usuário ID {usuario.id}: senha atualizada para hash.");
                    }
                    else
                    {
                        Console.WriteLine($"Usuário ID {usuario.id}: senha já está hashada.");
                    }
                }

                Console.WriteLine("Atualização de senhas finalizada.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }
        }

        private static string HashSenha(string senha)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(senha);
            byte[] hash = sha.ComputeHash(bytes);

            StringBuilder sb = new StringBuilder(hash.Length * 2);
            foreach (byte b in hash)
                sb.Append(b.ToString("x2"));

            return sb.ToString();
        }
    }
}
