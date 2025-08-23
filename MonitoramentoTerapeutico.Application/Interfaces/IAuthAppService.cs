using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IAuthAppService
    {
        Task<OAuthTokenResponse> AutenticarUsuario(string nomeUsuario, string senha);
        Task<OAuthTokenResponse> ObterTokenCliente(string clientId, string clientSecret);
    }
}
