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
    [Route("api/metricas")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class MetricasDesempenhoController(IMetricasDesempenhoAppService _metricasDesempenhoAppService) : ControllerBase
    {
        private readonly IMetricasDesempenhoAppService _metricasDesempenhoAppService = _metricasDesempenhoAppService;

        [Authorize(Policy = Policies.ClienteApiPolicy)]
        [HttpPost("criar")]
        public async Task<IActionResult> CriarMetricaDesempenho([FromBody] MetricaDesempenhoDto metrica)
        {
            if (metrica == null)
            {
                return BadRequest("Metrica de desempenho � obrigat�ria.");
            }

            try
            {
                var resultado = await _metricasDesempenhoAppService.CriarMetricaDesempenho(metrica);
                if (string.IsNullOrEmpty(resultado))
                {
                    return Ok(metrica);
                }
                else
                {
                    return BadRequest(resultado);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("listar")]
        public async Task<IActionResult> ListarMetricasDesempenhoPorPaciente([FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest("ID do paciente � obrigat�rio.");
            }

            try
            {
                var metricas = await _metricasDesempenhoAppService.ListarMetricasDesempenhoPorPaciente(pacienteId);
                return Ok(metricas);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}