using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Net.Mime;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/sessao-interativa")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class SessaoInterativaController(
        IApplicationLogger logger,
        ISessaoInterativaAppService sessaoAppService)
    {
        private readonly IApplicationLogger _logger = logger;
        private readonly ISessaoInterativaAppService _sessaoAppService = sessaoAppService;

        [HttpPost("salvar")]
        public async Task SalvarSessaoInterativa([FromBody] SessaoInterativa sessao)
        {
            await _sessaoAppService.SalvarSessaoInterativa(sessao);
        }
    }
}
