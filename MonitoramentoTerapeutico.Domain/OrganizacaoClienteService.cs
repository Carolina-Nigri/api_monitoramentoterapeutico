using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class OrganizacaoClienteService(IOrganizacaoClienteRepository organizacaoClienteRepository) : IOrganizacaoClienteService
    {
        private readonly IOrganizacaoClienteRepository _organizacaoClienteRepository = organizacaoClienteRepository;

        public async Task<bool> AdicionarOrganizacaoClienteAsync(OrganizacaoCliente organizacaoCliente)
        {
            return await _organizacaoClienteRepository.CriarOrganizacaoClienteAsync(organizacaoCliente);
        }

        public async Task<OrganizacaoCliente> BuscarOrganizacaoPorClientId(string clientId)
        {
            return await _organizacaoClienteRepository.BuscarOrganizacaoPorClientId(clientId);
        }

        public async Task<OrganizacaoCliente> BuscarOrganizacaoPorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            return await _organizacaoClienteRepository.BuscarOrganizacaoPorIdAsync(id);
        }

        public async Task<bool> AtualizarOrganizacaoClienteAsync(OrganizacaoCliente organizacao)
        {
            if (organizacao == null || string.IsNullOrWhiteSpace(organizacao.Id))
                return false;

            if (string.IsNullOrWhiteSpace(organizacao.Nome))
                return false;

            return await _organizacaoClienteRepository.AtualizarOrganizacaoClienteAsync(organizacao);
        }

        public async Task<bool> ValidarClientIdDisponivelAsync(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId))
                return false;

            var organizacaoExistente = await _organizacaoClienteRepository.BuscarOrganizacaoPorClientId(clientId);
            return organizacaoExistente == null;
        }

        public async Task<string> GerarNovoClientSecretAsync(string idOrganizacao)
        {
            if (string.IsNullOrWhiteSpace(idOrganizacao))
                throw new ArgumentException("ID da organização é obrigatório.");

            var organizacao = await _organizacaoClienteRepository.BuscarOrganizacaoPorIdAsync(idOrganizacao);
            if (organizacao == null)
                throw new InvalidOperationException("Organização não encontrada.");

            var novoClientSecret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            var secretHash = HashUtils.GerarHashSha256(novoClientSecret);

            organizacao.ClientSecret = secretHash;
            
            try
            {
                var sucesso = await _organizacaoClienteRepository.AtualizarOrganizacaoClienteAsync(organizacao);
                if (!sucesso)
                    throw new InvalidOperationException("Erro ao atualizar o client secret da organização.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Erro ao atualizar o client secret da organização.", ex);
            }

            return novoClientSecret;
        }
    }
}
