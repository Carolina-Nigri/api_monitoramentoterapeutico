using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class AuthService(
        IUsuariosService usuariosService,
        IOrganizacaoClienteService organizacaoClienteService,
        IPacientesService pacientesService) : IAuthService
    {
        private readonly IUsuariosService _usuariosService = usuariosService;
        private readonly IOrganizacaoClienteService _organizacaoClienteService = organizacaoClienteService;
        private readonly IPacientesService _pacientesService = pacientesService;

        public async Task<OrganizacaoCliente> AutenticarOrganizacaoCliente(string clientId, string secretCriptografado)
        {
            var organizacao = await _organizacaoClienteService.BuscarOrganizacaoPorClientId(clientId);
            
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

        public async Task<Paciente> AutenticarPaciente(string nomeUsuario, string senhaCriptografada)
        {
            var paciente = await _pacientesService.BuscarPacientePorNomeUsuario(nomeUsuario);

            if (paciente == null)
                return null;

            if (!string.Equals(paciente.SenhaJogo, senhaCriptografada, StringComparison.OrdinalIgnoreCase))
                return null;

            return paciente;
        }

        public async Task<bool> AlterarSenhaUsuario(string nomeUsuario, string senhaAtualCriptografada, string novaSenhaCriptografada)
        {
            var usuario = await AutenticarUsuario(nomeUsuario, senhaAtualCriptografada);

            if ( usuario == null )
                return false;

            usuario.Senha = novaSenhaCriptografada;
            var usuarioAtualizado = await _usuariosService.AtualizarUsuarioAsync(usuario);
            return usuarioAtualizado != null;
        }

        public async Task<bool> AlterarSenhaPaciente(string nomeUsuario, string senhaAtualCriptografada, string novaSenhaCriptografada)
        {
            var paciente = await AutenticarPaciente(nomeUsuario, senhaAtualCriptografada);

            if ( paciente == null )
                return false;

            paciente.SenhaJogo = novaSenhaCriptografada;
            return await _pacientesService.AtualizarPaciente(paciente);
        }
    }
}
