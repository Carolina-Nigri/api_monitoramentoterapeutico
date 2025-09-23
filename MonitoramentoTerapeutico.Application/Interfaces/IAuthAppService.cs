using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IAuthAppService
    {
        Task<bool> AutenticarPaciente(string nomeUsuario, string senha);
        Task<OAuthTokenResponse> AutenticarUsuario(string nomeUsuario, string senha);
        Task<OAuthTokenResponse> ObterTokenCliente(string clientId, string clientSecret);
        Task<bool> AlterarSenhaUsuario(string nomeUsuario, string senhaAtual, string novaSenha);
        Task<bool> AlterarSenhaPaciente(string nomeUsuario, string senhaAtual, string novaSenha);
    }
}
