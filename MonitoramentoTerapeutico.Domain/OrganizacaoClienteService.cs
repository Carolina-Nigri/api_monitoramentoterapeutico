using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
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
    }
}
