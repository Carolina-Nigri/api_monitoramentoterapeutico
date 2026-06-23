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
    [Route("api/categorias")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class CategoriaController(ICategoriaAppService categoriaAppService) : ControllerBase
    {
        private readonly ICategoriaAppService _categoriaAppService = categoriaAppService;

        [Authorize(Policy = Policies.AdministradorPolicy)]
        [HttpPost("criar")]
        public async Task<IActionResult> CriarCategoria([FromBody] CategoriaDto categoria)
        {
            if (categoria == null)
            {
                return BadRequest("Categoria é obrigatória.");
            }

            if (string.IsNullOrWhiteSpace(categoria.Nome) || string.IsNullOrWhiteSpace(categoria.ProtocoloId))
            {
                return BadRequest("Nome e protocolo da categoria são obrigatórios.");
            }

            try
            {
                var resultado = await _categoriaAppService.CriarCategoriaAsync(categoria);
                if (resultado)
                {
                    return Ok(categoria);
                }
                else
                {
                    var nomeJaExiste = await _categoriaAppService.VerificarNomeJaExisteNoProtocoloAsync(categoria.Nome, categoria.ProtocoloId);
                    if (nomeJaExiste)
                    {
                        return BadRequest("Já existe uma categoria com este nome neste protocolo.");
                    }
                    return BadRequest("Não foi possível criar a categoria.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.AdministradorPolicy)]
        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarCategoria([FromBody] CategoriaDto categoria)
        {
            if (categoria == null)
            {
                return BadRequest("Categoria é obrigatória.");
            }

            if (string.IsNullOrWhiteSpace(categoria.Id))
            {
                return BadRequest("ID da categoria é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(categoria.Nome))
            {
                return BadRequest("Nome da categoria é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(categoria.ProtocoloId))
            {
                var categoriaExistente = await _categoriaAppService.ObterCategoriaPorIdAsync(categoria.Id);
                if (categoriaExistente == null)
                {
                    return BadRequest("Categoria não encontrada.");
                }
                categoria.ProtocoloId = categoriaExistente.ProtocoloId;
            }

            try
            {
                var resultado = await _categoriaAppService.AtualizarCategoriaAsync(categoria);
                if (resultado)
                {
                    return Ok(categoria);
                }
                else
                {
                    var nomeJaExiste = await _categoriaAppService.VerificarNomeJaExisteNoProtocoloAsync(categoria.Nome, categoria.ProtocoloId, categoria.Id);
                    if (nomeJaExiste)
                    {
                        return BadRequest("Já existe uma categoria com este nome neste protocolo.");
                    }
                    return BadRequest("Não foi possível atualizar a categoria.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.AdministradorPolicy)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarCategoria(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID da categoria é obrigatório.");
            }

            try
            {
                var resultado = await _categoriaAppService.DeletarCategoriaAsync(id);
                if (resultado)
                {
                    return Ok("Categoria deletada com sucesso.");
                }
                else
                {
                    return BadRequest("Não foi possível deletar a categoria.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterCategoria(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return BadRequest("ID da categoria é obrigatório.");
            }

            try
            {
                var categoria = await _categoriaAppService.ObterCategoriaPorIdAsync(id);
                if (categoria != null)
                {
                    return Ok(categoria);
                }
                else
                {
                    return NotFound("Categoria não encontrada.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("listar")]
        public async Task<IActionResult> ListarCategorias()
        {
            try
            {
                var categorias = await _categoriaAppService.ListarCategoriasAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("protocolo/{protocoloId}")]
        public async Task<IActionResult> ListarCategoriasPorProtocolo(string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(protocoloId))
            {
                return BadRequest("ID do protocolo é obrigatório.");
            }

            try
            {
                var categorias = await _categoriaAppService.ListarCategoriasPorProtocoloAsync(protocoloId);
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
