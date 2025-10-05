using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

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

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpPost("salvar")]
        public async Task SalvarSessaoInterativa([FromBody] SessaoInterativaDto sessao)
        {
            await _sessaoAppService.SalvarSessaoInterativa(sessao);
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("listar")]
        public async Task<List<SessaoInterativaDto>> ListarSessoesInterativasPorPaciente(
            [FromQuery] string pacienteId,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            return await _sessaoAppService.BuscarSessoesInterativasPorPaciente(pacienteId, dataInicio, dataFim);
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("listar-por-usuario")]
        public async Task<List<SessaoInterativaDto>> ListarSessoesInterativasPorUsuario(
            [FromQuery] string usuarioId,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            return await _sessaoAppService.BuscarSessoesInterativasPorUsuario(usuarioId, dataInicio, dataFim);
        }
    }
}
