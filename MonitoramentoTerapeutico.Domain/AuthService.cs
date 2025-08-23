using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class AuthService(
        IUsuariosService usuariosService,
        IOrganizacaoClienteRepository organizacaoClienteRepository) : IAuthService
    {
        private readonly IUsuariosService _usuariosService = usuariosService;
        private readonly IOrganizacaoClienteRepository _organizacaoClienteRepository = organizacaoClienteRepository;

        public async Task<OrganizacaoCliente> AutenticarOrganizacaoCliente(string clientId, string secretCriptografado)
        {
            var organizacao = await _organizacaoClienteRepository.BuscarOrganizacaoPorClientId(clientId);
            
            if (organizacao == null || !string.Equals(organizacao.ClientSecret, secretCriptografado, StringComparison.OrdinalIgnoreCase))
                return null;

            return organizacao;
        }

        public async Task<Usuario> AutenticarUsuario(string nomeUsuario, string senhaCriptografada)
        {
            var usuario = await _usuariosService.BuscarDadosUsuario(nomeUsuario);

            if (usuario == null)
                return null;

            if (!string.Equals(usuario.Senha, senhaCriptografada, StringComparison.OrdinalIgnoreCase))
                return null;

            return usuario;
        }
    }
}
