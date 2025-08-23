using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Net.Mime;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/organizacao-cliente")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class OrganizacaoClienteController(
        IOrganizacaoClienteAppService organizacaoClienteAppService,
        IApplicationLogger logger) : ControllerBase
    {
        private readonly IOrganizacaoClienteAppService _organizacaoClienteAppService = organizacaoClienteAppService;
        private readonly IApplicationLogger _logger = logger;

        [HttpPost("criar")]
        public async Task<IActionResult> CriarOrganizacao([FromBody] OrganizacaoCliente request)
        {
            var resultado = await _organizacaoClienteAppService.CriarOrganizacaoClienteAsync(request);
            if ( resultado == null )
                return BadRequest(new { sucesso = false, mensagem = "Não foi possível criar a organização cliente." });

            return Ok(new
            {
                sucesso = true,
                organizacao = new
                {
                    resultado.Id,
                    resultado.Nome,
                    resultado.ClientId,
                    resultado.ClientSecret // ⚠️ Mostrar APENAS na criação
                }
            });
        }
    }
}
