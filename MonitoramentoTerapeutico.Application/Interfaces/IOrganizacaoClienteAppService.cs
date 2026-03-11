using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IOrganizacaoClienteAppService
    {
        Task<OrganizacaoCliente> CriarOrganizacaoClienteAsync(OrganizacaoClienteDto request);
        Task<OrganizacaoCliente> CriarOrganizacaoComAdministradorAsync(CriarOrganizacaoComAdministradorDto request);
        Task<OrganizacaoClienteDto> ObterOrganizacaoClientePorIdAsync(string id);
        Task<OrganizacaoClienteDto> AtualizarOrganizacaoClienteAsync(string id, OrganizacaoClienteDto dadosAtualizacao);
        Task<bool> ValidarClientIdAsync(string clientId);
        Task<string> GerarNovoClientSecretAsync(string idOrganizacao);
    }
}
