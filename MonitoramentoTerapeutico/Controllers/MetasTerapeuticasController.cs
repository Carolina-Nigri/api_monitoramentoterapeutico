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

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpPost("criar")]
        public async Task<IActionResult> CriarMetaTerapeutica([FromBody] MetaTerapeuticaDto meta)
        {
            if (meta == null)
            {
                return BadRequest("Meta terapêutica é obrigatória.");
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
                    return BadRequest("Não foi possível criar a meta terapêutica.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarMetaTerapeutica([FromBody] MetaTerapeuticaDto meta)
        {
            if (meta == null)
            {
                return BadRequest("Meta terapêutica é obrigatória.");
            }

            if (string.IsNullOrWhiteSpace(meta.Id))
            {
                return BadRequest("ID da meta terapêutica é obrigatório para atualização.");
            }

            if (string.IsNullOrWhiteSpace(meta.PacienteId))
            {
                return BadRequest("ID do paciente é obrigatório para atualização.");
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
                    return BadRequest("Não foi possível atualizar a meta terapêutica.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpDelete("deletar")]
        public async Task<IActionResult> DeletarMetaTerapeutica([FromQuery] string id, [FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID da meta terapêutica é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest("ID do paciente é obrigatório.");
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
                    return BadRequest("Não foi possível deletar a meta terapêutica.");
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
                return BadRequest("ID do paciente é obrigatório.");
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