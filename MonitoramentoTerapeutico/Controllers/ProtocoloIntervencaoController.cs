using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using System;
using System.Net.Mime;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/protocolos")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class ProtocoloIntervencaoController(IProtocoloIntervencaoAppService protocoloAppService) : ControllerBase
    {
        private readonly IProtocoloIntervencaoAppService _protocoloAppService = protocoloAppService;

        [Authorize(Policy = Policies.AdministradorPolicy)]
        [HttpPost("criar")]
        public async Task<IActionResult> CriarProtocolo([FromBody] ProtocoloIntervencaoDto protocolo)
        {
            if (protocolo == null)
            {
                return BadRequest("Protocolo é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(protocolo.Nome))
            {
                return BadRequest("Nome do protocolo é obrigatório.");
            }

            try
            {
                var resultado = await _protocoloAppService.CriarProtocoloAsync(protocolo);
                if (resultado)
                {
                    return Ok(protocolo);
                }
                else
                {
                    return BadRequest("Não foi possível criar o protocolo.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.AdministradorPolicy)]
        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarProtocolo(string id, [FromBody] ProtocoloIntervencaoDto protocolo)
        {
            if (protocolo == null)
            {
                return BadRequest("Protocolo é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID do protocolo é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(protocolo.Nome))
            {
                return BadRequest("Nome do protocolo é obrigatório.");
            }

            try
            {
                protocolo.Id = id;
                var resultado = await _protocoloAppService.AtualizarProtocoloAsync(protocolo);
                if (resultado)
                {
                    return Ok(protocolo);
                }
                else
                {
                    return BadRequest("Não foi possível atualizar o protocolo.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.AdministradorPolicy)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarProtocolo(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID do protocolo é obrigatório.");
            }

            try
            {
                var resultado = await _protocoloAppService.DeletarProtocoloAsync(id);
                if (resultado)
                {
                    return Ok("Protocolo deletado com sucesso.");
                }
                else
                {
                    return BadRequest("Não foi possível deletar o protocolo.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterProtocolo(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID do protocolo é obrigatório.");
            }

            try
            {
                var protocolo = await _protocoloAppService.ObterProtocoloPorIdAsync(id);
                if (protocolo != null)
                {
                    return Ok(protocolo);
                }
                else
                {
                    return NotFound("Protocolo não encontrado.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("listar/todos")]
        public async Task<IActionResult> ListarProtocolos()
        {
            try
            {
                var protocolos = await _protocoloAppService.ListarProtocolosAsync();
                return Ok(protocolos);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
