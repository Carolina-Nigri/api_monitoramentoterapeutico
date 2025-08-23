using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IOrganizacaoClienteAppService
    {
        Task<OrganizacaoCliente> CriarOrganizacaoClienteAsync(OrganizacaoCliente request);
    }
}
