using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
﻿using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Application
{
    public class OrganizacaoClienteAppService(
        IOrganizacaoClienteService organizacaoClienteService,
        IUsuariosAppService usuariosAppService,
        IMapper mapper)
        : IOrganizacaoClienteAppService
    {
        private readonly IOrganizacaoClienteService _organizacaoClienteService = organizacaoClienteService;
        private readonly IUsuariosAppService _usuariosAppService = usuariosAppService;
        private readonly IMapper _mapper = mapper;

        public async Task<OrganizacaoCliente> CriarOrganizacaoClienteAsync(OrganizacaoClienteDto request)
        {
            var clientSecret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            var secretHash = HashUtils.GerarHashSha256(clientSecret);

            var organizacao = new OrganizacaoCliente
            {
                Nome = request.Nome,
                AdministradorPrincipalId = request.AdministradorPrincipalId,
                ClientId = request.ClientId,
                ClientSecret = secretHash,
                DataCriacao = DateTime.UtcNow
            };

            var retorno = await _organizacaoClienteService.AdicionarOrganizacaoClienteAsync(organizacao);

            if ( !retorno ) return null;

            return new OrganizacaoCliente
            {
                Id = organizacao.Id,
                Nome = organizacao.Nome,
                ClientId = organizacao.ClientId,
                ClientSecret = clientSecret, // unica vez que o clientSecret é descriptografado
                AdministradorPrincipalId = organizacao.AdministradorPrincipalId,
                Ativo = true,
                DataCriacao = organizacao.DataCriacao
            };
        }

        public async Task<OrganizacaoClienteDto> ObterOrganizacaoClientePorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            var organizacao = await _organizacaoClienteService.BuscarOrganizacaoPorIdAsync(id);

            if (organizacao == null)
                return null;

            return _mapper.Map<OrganizacaoClienteDto>(organizacao);
        }

        public async Task<OrganizacaoClienteDto> AtualizarOrganizacaoClienteAsync(string id, OrganizacaoClienteDto dadosAtualizacao)
        {
            if (string.IsNullOrWhiteSpace(id) || dadosAtualizacao == null)
                return null;

            var sucesso = await _organizacaoClienteService.AtualizarOrganizacaoClienteAsync(_mapper.Map<OrganizacaoCliente>(dadosAtualizacao));
            if (!sucesso)
                return null;

            return dadosAtualizacao;
        }
    }
}
