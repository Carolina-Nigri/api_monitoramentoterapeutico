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
    }
}
