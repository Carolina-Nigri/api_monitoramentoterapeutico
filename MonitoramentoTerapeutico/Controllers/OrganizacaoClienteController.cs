using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/organizacao")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class OrganizacaoClienteController(
        IOrganizacaoClienteAppService organizacaoClienteAppService,
        IApplicationLogger logger) : ControllerBase
    {
        private readonly IOrganizacaoClienteAppService _organizacaoClienteAppService = organizacaoClienteAppService;
        private readonly IApplicationLogger _logger = logger;

        [HttpPost("criar")]
        public async Task<IActionResult> CriarOrganizacao([FromBody] OrganizacaoClienteDto request)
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

        [HttpGet("{idOrganizacao}")]
        public async Task<IActionResult> ObterOrganizacao(string idOrganizacao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idOrganizacao) )
                    return BadRequest(new { sucesso = false, mensagem = "ID da organização é obrigatório." });

                var organizacao = await _organizacaoClienteAppService.ObterOrganizacaoClientePorIdAsync(idOrganizacao);
                
                if (organizacao == null)
                    return NotFound(new { sucesso = false, mensagem = "Organização não encontrada." });

                return Ok(organizacao);
            }
            catch (System.Exception ex)
            {
                _logger.RegistrarException(ex, new Dictionary<string, string>
                {
                    ["OrganizacaoId"] = idOrganizacao,
                    ["Acao"] = "ObterOrganizacao"
                });

                return StatusCode(500, new { sucesso = false, mensagem = "Erro interno do servidor." });
            }
        }

        [HttpPut("{idOrganizacao}")]
        public async Task<IActionResult> AtualizarOrganizacao(string idOrganizacao, [FromBody] OrganizacaoClienteDto dados)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idOrganizacao))
                    return BadRequest(new { sucesso = false, mensagem = "ID da organização é obrigatório." });

                if (dados == null)
                    return BadRequest(new { sucesso = false, mensagem = "Dados para atualização são obrigatórios." });

                if (string.IsNullOrWhiteSpace(dados.Nome))
                    return BadRequest(new { sucesso = false, mensagem = "Nome da organização é obrigatório." });

                var organizacaoAtualizada = await _organizacaoClienteAppService.AtualizarOrganizacaoClienteAsync(idOrganizacao, dados);
                
                if (organizacaoAtualizada == null)
                    return NotFound(new { sucesso = false, mensagem = "Organização não encontrada." });

                return Ok(organizacaoAtualizada);
            }
            catch (System.Exception ex)
            {
                _logger.RegistrarException(ex, new Dictionary<string, string>
                {
                    ["OrganizacaoId"] = idOrganizacao,
                    ["Acao"] = "AtualizarOrganizacao"
            });

                return StatusCode(500, new { sucesso = false, mensagem = "Erro interno do servidor." });
            }
        }
    }
}
