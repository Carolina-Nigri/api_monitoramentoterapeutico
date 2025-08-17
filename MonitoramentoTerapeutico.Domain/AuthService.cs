using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class AuthService(IUsuariosRepository usuariosRepository) : IAuthService
    {
        private readonly IUsuariosRepository _usuariosRepository = usuariosRepository;

        public async Task<Usuario> AutenticarUsuario(string nomeUsuario, string senha)
        {
            var usuario = await _usuariosRepository.BuscarUsuarioPorNomeUsuario(nomeUsuario);

            if (usuario == null)
                return null;

            if (!string.Equals(usuario.Senha, senha, StringComparison.OrdinalIgnoreCase))
                return null;

            return usuario;
        }
    }
}
