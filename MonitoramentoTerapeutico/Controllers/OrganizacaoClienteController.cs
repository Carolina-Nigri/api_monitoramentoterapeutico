using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared;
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
        public async Task<IActionResult> CriarOrganizacaoComAdministrador([FromBody] CriarOrganizacaoComAdministradorDto request)
        {
            try
            {
                if (request == null)
                    return BadRequest(new { sucesso = false, mensagem = "Dados são obrigatórios." });

                if (string.IsNullOrWhiteSpace(request.NomeOrganizacao))
                    return BadRequest(new { sucesso = false, mensagem = "Nome da organização é obrigatório." });

                if (string.IsNullOrWhiteSpace(request.CpfAdministrador))
                    return BadRequest(new { sucesso = false, mensagem = "CPF do administrador é obrigatório." });

                if (string.IsNullOrWhiteSpace(request.NomeAdministrador))
                    return BadRequest(new { sucesso = false, mensagem = "Nome do administrador é obrigatório." });

                if (string.IsNullOrWhiteSpace(request.NomeUsuarioAdministrador))
                    return BadRequest(new { sucesso = false, mensagem = "Nome de usuário do administrador é obrigatório." });

                if (string.IsNullOrWhiteSpace(request.EmailAdministrador))
                    return BadRequest(new { sucesso = false, mensagem = "Email do administrador é obrigatório." });

                if (string.IsNullOrWhiteSpace(request.SenhaAdministrador))
                    return BadRequest(new { sucesso = false, mensagem = "Senha do administrador é obrigatória." });

                var resultado = await _organizacaoClienteAppService.CriarOrganizacaoComAdministradorAsync(request);
                
                if (resultado == null)
                    return BadRequest(new { sucesso = false, mensagem = "Não foi possível criar a organização com administrador." });

                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Organização e administrador criados com sucesso.",
                    organizacao = new
                    {
                        resultado.Id,
                        resultado.Nome,
                        resultado.ClientId,
                        resultado.AdministradorPrincipalId
                    }
                });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.RegistrarException(ex, new Dictionary<string, string>
                {
                    ["Acao"] = "CriarOrganizacaoComAdministrador",
                    ["NomeOrganizacao"] = request?.NomeOrganizacao ?? "N/A"
                });

                return StatusCode(500, new { sucesso = false, mensagem = "Erro interno do servidor." });
            }
        }

        [HttpGet("validar-client-id")]
        public async Task<IActionResult> ValidarClientId([FromQuery] string clientId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(clientId))
                    return BadRequest(new { sucesso = false, mensagem = "ClientId é obrigatório." });

                var disponivel = await _organizacaoClienteAppService.ValidarClientIdAsync(clientId);
                
                return Ok(new
                {
                    sucesso = true,
                    clientId,
                    disponivel,
                    mensagem = disponivel ? "ClientId está disponível." : "ClientId já está em uso."
                });
            }
            catch (System.Exception ex)
            {
                _logger.RegistrarException(ex, new Dictionary<string, string>
                {
                    ["Acao"] = "ValidarClientId",
                    ["ClientId"] = clientId ?? "N/A"
                });

                return StatusCode(500, new { sucesso = false, mensagem = "Erro interno do servidor." });
            }
        }

        [Authorize(Policy = AppConstants.Policies.AdministradorPolicy)]
        [HttpPost("{idOrganizacao}/novo-client-secret")]
        public async Task<IActionResult> GerarNovoClientSecret(string idOrganizacao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(idOrganizacao))
                    return BadRequest(new { sucesso = false, mensagem = "ID da organização é obrigatório." });

                var novoClientSecret = await _organizacaoClienteAppService.GerarNovoClientSecretAsync(idOrganizacao);
                
                return Ok(new
                {
                    sucesso = true,
                    mensagem = "Novo ClientSecret gerado com sucesso.",
                    organizacaoId = idOrganizacao,
                    clientSecret = novoClientSecret // ⚠️ Mostrar APENAS uma vez
                });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
            catch (System.Exception ex)
            {
                _logger.RegistrarException(ex, new Dictionary<string, string>
                {
                    ["Acao"] = "GerarNovoClientSecret",
                    ["OrganizacaoId"] = idOrganizacao ?? "N/A"
                });

                return StatusCode(500, new { sucesso = false, mensagem = "Erro interno do servidor." });
            }
        }

        [Authorize]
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

        [Authorize(Policy = AppConstants.Policies.AdministradorPolicy)]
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
