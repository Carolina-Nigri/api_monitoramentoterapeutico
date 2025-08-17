using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IAuthAppService
    {
        Task<LoginResponse> AutenticarUsuario(LoginRequest request);
    }
}
