using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class SessaoInterativaAppService(ISessaoInterativaService sessaoInterativaService) : ISessaoInterativaAppService
    {
        private readonly ISessaoInterativaService _sessaoInterativaService = sessaoInterativaService;

         public async Task SalvarSessaoInterativa(SessaoInterativa sessao)
         {
            await _sessaoInterativaService.SalvarSessaoInterativa(sessao);
         }
    }
}
