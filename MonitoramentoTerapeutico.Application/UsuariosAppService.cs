using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class UsuariosAppService(
        IUsuariosService usuariosService,
        IMapper mapper) : IUsuariosAppService
    {
        private readonly IUsuariosService _usuariosService = usuariosService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> CriarUsuarioAsync(Usuario usuario)
        {
            var senha = $"{usuario.NomeUsuario}@123";
            usuario.Senha = HashUtils.GerarHashSha256(senha);
            usuario.DataCriacao = DateTime.UtcNow;
            usuario.Ativo = true;
            return await _usuariosService.CriarUsuarioAsync(usuario);
        }

        public async Task<List<UsuarioDto>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta)
        {
            var usuarios = await _usuariosService.BuscarListaCuidadoresPorTerapeuta(idTerapeuta);
            return _mapper.Map<List<UsuarioDto>>(usuarios);
        }

        public async Task<UsuarioDto> BuscarDadosUsuario(string nomeUsuario)
        {
            var usuario = await _usuariosService.BuscarDadosUsuario(nomeUsuario);
            return _mapper.Map<UsuarioDto>(usuario);
        }

        public async Task<List<UsuarioDto>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario)
        {
            var usuarios = await _usuariosService.BuscarMembrosOrganizacaoPorTipoUsuario(idOrganizacao, tipoUsuario);
            return _mapper.Map<List<UsuarioDto>>(usuarios);
        }
    }
}
