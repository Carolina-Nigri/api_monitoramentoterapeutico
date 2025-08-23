using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IAuthService
    {
        Task<Usuario> AutenticarUsuario(string nomeUsuario, string senha);
        Task<OrganizacaoCliente> AutenticarOrganizacaoCliente(string clientId, string clientSecret);
    }
}
