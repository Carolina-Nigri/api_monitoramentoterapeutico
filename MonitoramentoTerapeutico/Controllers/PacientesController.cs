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
        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarPaciente([FromBody] Paciente paciente)
        {
            if (string.IsNullOrWhiteSpace(paciente.Id))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do paciente é obrigatório para atualização." });
            }

            if (string.IsNullOrWhiteSpace(paciente.TerapeutaId))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do terapeuta é obrigatório para atualização." });
            }

            try
            {
                var resultado = await _pacientesAppService.AtualizarPaciente(paciente);
                if (resultado)
                {
                    return Ok(new { sucesso = true, mensagem = "Paciente atualizado com sucesso." });
                }
                else
                {
                    return BadRequest(new { sucesso = false, mensagem = "Não foi possível atualizar o paciente." });
                }
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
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

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("cuidadores")]
        public async Task<IActionResult> ObterCuidadoresPorIdPaciente([FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest("ID do paciente é obrigatório.");
            }

            var cuidadores = await _pacientesAppService.ObterCuidadoresPorIdPaciente(pacienteId);
            return Ok(cuidadores);
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpPost("adicionar-cuidador")]
        public async Task<IActionResult> AdicionarCuidadorAPaciente([FromQuery] string cuidadorId, [FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do paciente é obrigatório." });
            }

            if (string.IsNullOrWhiteSpace(cuidadorId))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do cuidador é obrigatório." });
            }

            var resultado = await _pacientesAppService.AdicionarCuidadorAPaciente(cuidadorId, pacienteId);
            
            if (resultado)
            {
                return Ok(new { sucesso = true, mensagem = "Cuidador adicionado ao paciente com sucesso." });
            }
            else
            {
                return BadRequest(new { sucesso = false, mensagem = "Não foi possível adicionar o cuidador. O relacionamento pode já existir." });
            }
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpDelete("cuidador")]
        public async Task<IActionResult> RemoverCuidadorDePaciente([FromQuery] string cuidadorId, [FromQuery] string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do paciente é obrigatório." });
            }

            if (string.IsNullOrWhiteSpace(cuidadorId))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do cuidador é obrigatório." });
            }

            var resultado = await _pacientesAppService.RemoverCuidadorDePaciente(cuidadorId, pacienteId);
            
            if (resultado)
            {
                return Ok(new { sucesso = true, mensagem = "Relacionamento cuidador-paciente removido com sucesso." });
            }
            else
            {
                return BadRequest(new { sucesso = false, mensagem = "Não foi possível remover o relacionamento. O relacionamento pode não existir." });
            }
        }
    }
}
