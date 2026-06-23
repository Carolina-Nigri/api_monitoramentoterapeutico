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
    [Route("api/metas")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class MetasTerapeuticasController(IMetasTerapeuticasAppService metasTerapeuticasAppService) : ControllerBase
    {
        private readonly IMetasTerapeuticasAppService _metasTerapeuticasAppService = metasTerapeuticasAppService;

        [Authorize(Policy = Policies.TerapeutaPolicy)]
        [HttpPost("criar")]
        public async Task<IActionResult> CriarMetaTerapeutica([FromBody] MetaTerapeuticaDto meta)
        {
            if (meta == null)
            {
                return BadRequest("Meta terap�utica � obrigat�ria.");
            }

            try
            {
                var resultado = await _metasTerapeuticasAppService.CriarMetaTerapeuticaAsync(meta);
                if (resultado)
                {
                    return Ok(meta);
                }
                else
                {
                    return BadRequest("N�o foi poss�vel criar a meta terap�utica.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.TerapeutaPolicy)]
        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarMetaTerapeutica([FromBody] MetaTerapeuticaDto meta)
        {
            if (meta == null)
            {
                return BadRequest("Meta terap�utica � obrigat�ria.");
            }

            if (string.IsNullOrWhiteSpace(meta.Id))
            {
                return BadRequest("ID da meta terap�utica � obrigat�rio para atualiza��o.");
            }

            if (string.IsNullOrWhiteSpace(meta.PacienteId))
            {
                return BadRequest("ID do paciente � obrigat�rio para atualiza��o.");
            }

            try
            {
                var resultado = await _metasTerapeuticasAppService.AtualizarMetaTerapeuticaAsync(meta);
                if (resultado)
                {
                    return Ok(new { sucesso = true });
                }
                else
                {
                    return BadRequest("N�o foi poss�vel atualizar a meta terap�utica.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.TerapeutaPolicy)]
        [HttpDelete("deletar")]
        public async Task<IActionResult> DeletarMetaTerapeutica([FromQuery] string id, [FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID da meta terap�utica � obrigat�rio.");
            }

            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest("ID do paciente � obrigat�rio.");
            }

            try
            {
                var resultado = await _metasTerapeuticasAppService.DeletarMetaTerapeuticaAsync(id, pacienteId);
                if (resultado)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest("N�o foi poss�vel deletar a meta terap�utica.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("paciente/listar")]
        public async Task<IActionResult> ListarMetasTerapeuticasPorPaciente([FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest("ID do paciente � obrigat�rio.");
            }

            try
            {
                var metas = await _metasTerapeuticasAppService.ListarMetasTerapeuticasPorPacienteAsync(pacienteId);
                return Ok(metas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}