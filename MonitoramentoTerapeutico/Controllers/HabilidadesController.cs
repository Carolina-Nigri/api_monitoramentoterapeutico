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
    [Route("api/habilidades")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    [Authorize]
    public class HabilidadesController(IHabilidadesAppService habilidadesAppService) : ControllerBase
    {
        private readonly IHabilidadesAppService _habilidadesAppService = habilidadesAppService;

        [HttpPost("criar")]
        [Authorize(Policy = Policies.AdministradorPolicy)]
        public async Task<IActionResult> CriarHabilidade([FromBody] HabilidadeDto habilidadeDto)
        {
            if (habilidadeDto == null || string.IsNullOrWhiteSpace(habilidadeDto.Nome))
                return BadRequest("Nome da habilidade é obrigatório.");

            if (string.IsNullOrWhiteSpace(habilidadeDto.CategoriaId))
                return BadRequest("ID da categoria é obrigatório.");

            if (string.IsNullOrWhiteSpace(habilidadeDto.ProtocoloId))
                return BadRequest("ID do protocolo é obrigatório.");

            try
            {
                var resultado = await _habilidadesAppService.CriarHabilidadeAsync(habilidadeDto);
                if (resultado)
                    return Ok(habilidadeDto);
                
                var nomeJaExiste = await _habilidadesAppService.VerificarNomeJaExisteNaCategoriaAsync(
                    habilidadeDto.Nome, 
                    habilidadeDto.CategoriaId, 
                    habilidadeDto.ProtocoloId);
                if (nomeJaExiste)
                {
                    return BadRequest("Já existe uma habilidade com este nome nesta categoria.");
                }
                return BadRequest("Não foi possível criar a habilidade.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("atualizar")]
        [Authorize(Policy = Policies.AdministradorPolicy)]
        public async Task<IActionResult> AtualizarHabilidade([FromBody] HabilidadeDto habilidadeDto)
        {
            if (habilidadeDto == null || string.IsNullOrWhiteSpace(habilidadeDto.Id))
                return BadRequest("ID da habilidade é obrigatório.");

            if (string.IsNullOrWhiteSpace(habilidadeDto.Nome))
                return BadRequest("Nome da habilidade é obrigatório.");

            if (string.IsNullOrWhiteSpace(habilidadeDto.ProtocoloId))
                return BadRequest("ID do protocolo é obrigatório.");

            try
            {
                var resultado = await _habilidadesAppService.AtualizarHabilidadeAsync(habilidadeDto);
                if (resultado)
                    return Ok(habilidadeDto);
                
                var nomeJaExiste = await _habilidadesAppService.VerificarNomeJaExisteNaCategoriaAsync(
                    habilidadeDto.Nome, 
                    habilidadeDto.CategoriaId, 
                    habilidadeDto.ProtocoloId,
                    habilidadeDto.Id);
                if (nomeJaExiste)
                {
                    return BadRequest("Já existe uma habilidade com este nome nesta categoria.");
                }
                return BadRequest("Não foi possível atualizar a habilidade.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = Policies.AdministradorPolicy)]
        public async Task<IActionResult> DeletarHabilidade(string id, [FromQuery] string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(protocoloId))
                return BadRequest("ID da habilidade e protocolo são obrigatórios.");

            var resultado = await _habilidadesAppService.DeletarHabilidadeAsync(id, protocoloId);
            if (resultado)
                return Ok();
            return NotFound("Habilidade não encontrada.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterHabilidade(string id, [FromQuery] string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(protocoloId))
                return BadRequest("ID da habilidade e protocolo são obrigatórios.");

            var habilidade = await _habilidadesAppService.ObterHabilidadePorIdAsync(id, protocoloId);
            if (habilidade == null)
                return NotFound();
            return Ok(habilidade);
        }

        [HttpGet("protocolo/{protocoloId}")]
        public async Task<IActionResult> ListarHabilidadesPorProtocolo(string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(protocoloId))
                return BadRequest("ID do protocolo é obrigatório.");

            var habilidades = await _habilidadesAppService.ListarHabilidadesPorProtocoloAsync(protocoloId);
            return Ok(habilidades);
        }

        [HttpGet("categoria/{categoriaId}")]
        public async Task<IActionResult> ListarHabilidadesPorCategoria(string categoriaId, [FromQuery] string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(categoriaId) || string.IsNullOrWhiteSpace(protocoloId))
                return BadRequest("ID da categoria e protocolo são obrigatórios.");

            var habilidades = await _habilidadesAppService.ListarHabilidadesPorCategoriaAsync(categoriaId, protocoloId);
            return Ok(habilidades);
        }

        [HttpGet("lista")]
        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            return await _habilidadesAppService.BuscarListaHabilidades();
        }
    }
}
