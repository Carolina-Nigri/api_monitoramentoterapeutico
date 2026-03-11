using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class UsuariosService(
        IUsuariosRepository usuariosRepository,
        IPacientesService pacientesService
        ) : IUsuariosService
    {
        private readonly IUsuariosRepository _usuariosRepository = usuariosRepository;
        private readonly IPacientesService _pacientesService = pacientesService;

        public async Task<Usuario> CriarUsuarioAsync(Usuario novoUsuario, string idPaciente)
        {
            var usuario = await _usuariosRepository.BuscarUsuarioPorNomeUsuario(novoUsuario.NomeUsuario);
            if (usuario != null)
            {
                throw new Exception("O nome de usuário fornecido já existe.");
            }
            
            var sucesso = await _usuariosRepository.CriarUsuarioAsync(novoUsuario);
            if (!sucesso)
            {
                return null;
            }

            if (novoUsuario.Tipo == AppConstants.TipoUsuario.Cuidador && !string.IsNullOrEmpty(idPaciente))
            {
                await _pacientesService.AdicionarCuidadorAPaciente(novoUsuario.Id, idPaciente);
            }
            
            return novoUsuario;
        }

        public async Task<Usuario> AtualizarUsuarioAsync(Usuario usuario)
        {
            var sucesso = await _usuariosRepository.AtualizarUsuarioAsync(usuario);
            if (!sucesso)
            {
                return null;
            }
            
            return usuario;
        }

        public async Task<List<Usuario>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta)
        {
            return await _usuariosRepository.BsucarListaCuidadoresPorTerapeuta(idTerapeuta);
        }

        public async Task<Usuario> BuscarDadosUsuario(string nomeUsuario)
        {
            return await _usuariosRepository.BuscarUsuarioPorNomeUsuario(nomeUsuario);
        }

        public async Task<List<Usuario>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario)
        {
            return await _usuariosRepository.BuscarMembrosOrganizacaoPorTipoUsuario(idOrganizacao, tipoUsuario);
        }

        public async Task<List<Usuario>> BuscarUsuariosPorListaDeIds(List<string> usuarioIds)
        {
            return await _usuariosRepository.BuscarUsuariosPorListaDeIds(usuarioIds);
        }

        public async Task<bool> ValidarNomeUsuarioAsync(string nomeUsuario)
        {
            return await _usuariosRepository.ValidarNomeUsuarioAsync(nomeUsuario);
        }

        public async Task<bool> DeletarUsuarioAsync(string idUsuario)
        {
            return await _usuariosRepository.DeletarUsuarioAsync(idUsuario);
        }
    }
}
