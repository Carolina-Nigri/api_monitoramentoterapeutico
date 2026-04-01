using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Security.Claims;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/observacoes-familiares")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    [Authorize]
    public class ObservacaoFamiliarController(
        IObservacaoFamiliarAppService observacaoAppService) : ControllerBase
    {
        private readonly IObservacaoFamiliarAppService _observacaoAppService = observacaoAppService;

        private string ObterUsuarioId()
        {
            return User.FindFirst(ClaimTypes.Name)?.Value ?? 
                   User.FindFirst("sub")?.Value ?? 
                   User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        /// <summary>
        /// Submeter nova observação (Familiar/Cuidador)
        /// </summary>
        [HttpPost]
        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        public async Task<IActionResult> SubmeterObservacao([FromBody] SubmeterObservacaoDTO dto)
        {
            if (dto == null)
                return BadRequest("Dados da observação são obrigatórios");

            if (string.IsNullOrWhiteSpace(dto.PacienteId))
                return BadRequest("PacienteId é obrigatório");

            try
            {
                var usuarioId = ObterUsuarioId();
                if (string.IsNullOrWhiteSpace(usuarioId))
                    return Unauthorized("Usuário não identificado");

                var resultado = await _observacaoAppService.SubmeterObservacao(dto, usuarioId);
                Console.WriteLine($"🔍 Controller retornando: {System.Text.Json.JsonSerializer.Serialize(resultado)}");
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔍 Controller erro: {ex.Message}\n{ex.StackTrace}");
                return BadRequest($"Erro ao submeter observação: {ex.Message}");
            }
        }

        /// <summary>
        /// Atualizar observação existente (Familiar/Cuidador - apenas sua própria)
        /// </summary>
        [HttpPut("{id}")]
        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        public async Task<IActionResult> AtualizarObservacao(string id, [FromBody] SubmeterObservacaoDTO dto)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Id da observação é obrigatório");

            if (dto == null)
                return BadRequest("Dados da observação são obrigatórios");

            try
            {
                var usuarioId = ObterUsuarioId();
                if (string.IsNullOrWhiteSpace(usuarioId))
                    return Unauthorized("Usuário não identificado");

                var resultado = await _observacaoAppService.AtualizarObservacao(id, dto, usuarioId);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao atualizar observação: {ex.Message}");
            }
        }

        /// <summary>
        /// Buscar observação por ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Id é obrigatório");

            try
            {
                var resultado = await _observacaoAppService.BuscarPorId(id);
                if (resultado == null)
                    return NotFound($"Observação com id {id} não encontrada");

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao buscar observação: {ex.Message}");
            }
        }

        /// <summary>
        /// Listar observações de um paciente (Terapeuta/Cuidador)
        /// </summary>
        [HttpGet("paciente/{pacienteId}")]
        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        public async Task<IActionResult> ListarObservacoesPorPaciente(
            string pacienteId,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return BadRequest("PacienteId é obrigatório");

            try
            {
                var resultado = await _observacaoAppService.ListarObservacoesPorPaciente(pacienteId, dataInicio, dataFim);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao listar observações: {ex.Message}");
            }
        }

        /// <summary>
        /// Obter histórico do familiar (Cuidador - apenas suas observações)
        /// </summary>
        [HttpGet("meus-registros")]
        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        public async Task<IActionResult> ObterHistoricoCuidador(
            [FromQuery] string pacienteId = null,
            [FromQuery] int dias = 30)
        {
            try
            {
                var usuarioId = ObterUsuarioId();
                if (string.IsNullOrWhiteSpace(usuarioId))
                    return Unauthorized("Usuário não identificado");

                if (string.IsNullOrWhiteSpace(pacienteId))
                    return BadRequest("PacienteId é obrigatório");

                var dataFim = DateTime.UtcNow;
                var dataInicio = dataFim.AddDays(-dias);

                var resultado = await _observacaoAppService.ListarObservacoesPorPaciente(pacienteId, dataInicio, dataFim);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao obter histórico: {ex.Message}");
            }
        }

        /// <summary>
        /// Comparativo de observações (Terapeuta)
        /// Busca observação familiar para uma data específica de um paciente
        /// </summary>
        [HttpGet("comparativo")]
        [Authorize(Policy = Policies.TerapeutaPolicy)]
        public async Task<IActionResult> ObterComparativo(
            [FromQuery] string pacienteId,
            [FromQuery] DateTime data)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return BadRequest("PacienteId é obrigatório");

            try
            {
                var observacao = await _observacaoAppService.BuscarPorPacienteEData(pacienteId, data);
                
                return Ok(new
                {
                    paciente_id = pacienteId,
                    data = data.Date,
                    familiar = observacao
                });
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao obter comparativo: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletar observação (Cuidador - apenas suas observações)
        /// </summary>
        [HttpDelete("{id}")]
        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        public async Task<IActionResult> DeletarObservacao(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Id é obrigatório");

            try
            {
                var usuarioId = ObterUsuarioId();
                if (string.IsNullOrWhiteSpace(usuarioId))
                    return Unauthorized("Usuário não identificado");

                var resultado = await _observacaoAppService.DeletarObservacao(id, usuarioId);
                if (!resultado)
                    return NotFound($"Observação com id {id} não encontrada");

                return Ok(new { mensagem = "Observação deletada com sucesso" });
            }
            catch (Exception ex)
            {
                return BadRequest($"Erro ao deletar observação: {ex.Message}");
            }
        }
    }
}
