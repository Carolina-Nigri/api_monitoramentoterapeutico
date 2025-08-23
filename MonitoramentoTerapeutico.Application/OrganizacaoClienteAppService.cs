using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class OrganizacaoClienteAppService(IOrganizacaoClienteService organizacaoClienteService)
        : IOrganizacaoClienteAppService
    {
        private readonly IOrganizacaoClienteService _organizacaoClienteService = organizacaoClienteService;

        public async Task<OrganizacaoCliente> CriarOrganizacaoClienteAsync(OrganizacaoCliente request)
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

            if(!retorno) return null;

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
    }
}
