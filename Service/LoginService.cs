using BottleStoreCaixa.Dao;
using BottleStoreCaixa.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BottleStoreCaixa.Services
{
    public class LoginService
    {
        private readonly UsuarioDao usuarioDao = new UsuarioDao();

        public Usuario FazerLogin(string login, string senha)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("Login não pode estar vazio.", nameof(login));

            if (string.IsNullOrWhiteSpace(senha))
                throw new ArgumentException("Senha não pode estar vazia.", nameof(senha));

            // Hash da senha para comparar com o banco
            string senhaHash = SecurityService.HashSenha(senha);

            // Busca usuário pelo login e senha hash
            Usuario usuario = usuarioDao.BuscarPorLoginSenha(login, senhaHash);

            if (usuario == null)
                throw new UnauthorizedAccessException("Usuário ou senha inválidos.");

            // Atualiza o último login após sucesso
            usuarioDao.AtualizarUltimoLogin(usuario.Id);

            return usuario;
        }
    }
}
