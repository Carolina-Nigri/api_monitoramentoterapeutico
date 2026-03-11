using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IOrganizacaoClienteService
    {
        Task<bool> AdicionarOrganizacaoClienteAsync(OrganizacaoCliente organizacaoCliente);
        Task<OrganizacaoCliente> BuscarOrganizacaoPorClientId(string clientId);
        Task<OrganizacaoCliente> BuscarOrganizacaoPorIdAsync(string id);
        Task<bool> AtualizarOrganizacaoClienteAsync(OrganizacaoCliente organizacao);
        Task<bool> ValidarClientIdDisponivelAsync(string clientId);
        Task<string> GerarNovoClientSecretAsync(string idOrganizacao);
    }
}
