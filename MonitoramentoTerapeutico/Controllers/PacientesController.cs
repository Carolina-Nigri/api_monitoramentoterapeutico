using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/pacientes")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class PacientesController(IPacientesAppService pacientesAppService) : ControllerBase
    {
        private readonly IPacientesAppService _pacientesAppService = pacientesAppService;

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpPost("criar-paciente")]
        public async Task<IActionResult> CriarPaciente([FromBody] Paciente paciente)
        {
            var resultado = await _pacientesAppService.CriarPaciente(paciente);
            if ( resultado )
                return Ok(new { sucesso = true });
            return BadRequest(new { sucesso = false, mensagem = "Não foi possível criar o paciente." });
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("terapeuta/listar-pacientes")]
        public async Task<List<PacienteDto>> ListarPacientesPorIdTerapeuta([FromQuery] string idTerapeuta)
        {
            return await _pacientesAppService.ListarPacientes(idTerapeuta);
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("cuidador/listar-pacientes")]
        public async Task<List<PacienteDto>> ListarPacientesPorIdCuidador([FromQuery] string idCuidador)
        {
            return await _pacientesAppService.ListarPacientes(idCuidador, true);
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("validar-nome-usuario")]
        public async Task<IActionResult> ValidarNomeUsuarioDoPaciente([FromQuery] string nomeUsuario)
        {
            if (string.IsNullOrWhiteSpace(nomeUsuario))
            {
                return BadRequest(new { sucesso = false, mensagem = "Nome de usuário é obrigatório." });
            }

            var existe = await _pacientesAppService.ValidarNomeUsuarioDoPaciente(nomeUsuario);
            return Ok(new { sucesso = true, existe });
        }
    }
}
