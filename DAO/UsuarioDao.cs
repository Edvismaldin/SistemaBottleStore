using BottleStoreCaixa.Conexao;
using BottleStoreCaixa.Model;
using BottleStoreCaixa.Services;
using MySql.Data.MySqlClient;
using System;

public class UsuarioDao
{
    // Busca usuário pelo login e senha hash, apenas usuários ativos
    public Usuario? BuscarPorLoginSenha(string login, string senhaHash)
    {
        using var conn = MySqlConnectionFactory.GetConnection();
        conn.Open();

        string sql = "SELECT * FROM usuario WHERE login = @login AND senha = @senha AND ativo = 1";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@senha", senhaHash);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Usuario
            {
                Id = reader.GetInt32("id"),
                Nome = reader.GetString("nome"),
                Login = reader.GetString("login"),
                Senha = reader.GetString("senha"),
                Perfil = reader.GetString("perfil"),
                DataCriacao = reader.IsDBNull(reader.GetOrdinal("data_criacao")) ? default : reader.GetDateTime("data_criacao"),
                UltimoLogin = reader.IsDBNull(reader.GetOrdinal("ultimo_login")) ? default : reader.GetDateTime("ultimo_login"),
                Ativo = reader.GetBoolean("ativo")
            };
        }
        return null; // Usuário não encontrado
    }

    // Atualiza o último login para o usuário com id informado
    public void AtualizarUltimoLogin(int usuarioId)
    {
        using var conn = MySqlConnectionFactory.GetConnection();
        conn.Open();

        string sql = "UPDATE usuario SET ultimo_login = @ultimo_login WHERE id = @id";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ultimo_login", DateTime.Now);
        cmd.Parameters.AddWithValue("@id", usuarioId);

        cmd.ExecuteNonQuery();
    }

    // Método para adicionar novo usuário com validação de login duplicado
    public bool Adicionar(Usuario usuario)
    {
        try
        {
            using var conn = MySqlConnectionFactory.GetConnection();
            conn.Open();

            // Verifica se o login já existe para evitar duplicidade
            string verificarLogin = "SELECT COUNT(*) FROM usuario WHERE login = @login";
            using var cmdVerificar = new MySqlCommand(verificarLogin, conn);
            cmdVerificar.Parameters.AddWithValue("@login", usuario.Login);
            long count = (long)cmdVerificar.ExecuteScalar();

            if (count > 0)
            {
                Console.WriteLine("⚠ Este login já está cadastrado. Escolha outro.");
                return false;
            }

            // Se as datas estiverem zeradas, atribui data atual
            if (usuario.DataCriacao == default) usuario.DataCriacao = DateTime.Now;
            if (usuario.UltimoLogin == default) usuario.UltimoLogin = DateTime.Now;
            usuario.Ativo = true;

            // Verifica se a senha já está com hash (64 caracteres para SHA256 em hexadecimal)
            if (usuario.Senha.Length != 64)
            {
                usuario.Senha = SecurityService.HashSenha(usuario.Senha);
            }

            string sql = @"
                INSERT INTO usuario 
                    (nome, login, senha, perfil, data_criacao, ultimo_login, ativo) 
                VALUES 
                    (@nome, @login, @senha, @perfil, @data_criacao, @ultimo_login, @ativo)";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", usuario.Nome);
            cmd.Parameters.AddWithValue("@login", usuario.Login);
            cmd.Parameters.AddWithValue("@senha", usuario.Senha);
            cmd.Parameters.AddWithValue("@perfil", usuario.Perfil);
            cmd.Parameters.AddWithValue("@data_criacao", usuario.DataCriacao);
            cmd.Parameters.AddWithValue("@ultimo_login", usuario.UltimoLogin);
            cmd.Parameters.AddWithValue("@ativo", usuario.Ativo ? 1 : 0);

            int linhasAfetadas = cmd.ExecuteNonQuery();
            return linhasAfetadas > 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Erro no banco: {ex.Message}");
            return false;
        }
    }

    internal Usuario BuscarPorLogin(string login)
    {
        throw new NotImplementedException();
    }
}
