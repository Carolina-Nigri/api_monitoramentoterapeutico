using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IOrganizacaoClienteRepository
    {
        Task<bool> CriarOrganizacaoClienteAsync(OrganizacaoCliente organizacao);
        Task<OrganizacaoCliente> BuscarOrganizacaoPorClientId(string clientId);
        Task<OrganizacaoCliente> BuscarOrganizacaoPorIdAsync(string id);
        Task<bool> AtualizarOrganizacaoClienteAsync(OrganizacaoCliente organizacao);
    }
}
