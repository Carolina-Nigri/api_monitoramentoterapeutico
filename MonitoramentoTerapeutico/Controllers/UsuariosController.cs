using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Net.Mime;
using System.Security.Claims;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/usuarios")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class UsuariosController(IUsuariosAppService usuariosAppService) : ControllerBase
    {
        private readonly IUsuariosAppService _usuariosAppService = usuariosAppService;

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpPost("criar/{tipo}")]
        public async Task<IActionResult> CriarUsuarioPorTipo(
            [FromRoute] string tipo,
            [FromBody] UsuarioDto usuario,
            [FromBody] string senha = null,
            [FromQuery] string idPaciente = null)
        {
            tipo = tipo.ToUpper();
            usuario.Tipo = tipo switch
            {
                TipoUsuario.Administrador => TipoUsuario.Administrador,
                TipoUsuario.Terapeuta => TipoUsuario.Terapeuta,
                TipoUsuario.Cuidador => TipoUsuario.Cuidador,
                TipoUsuario.Assistente => TipoUsuario.Assistente,
                _ => null
            };

            if (usuario.Tipo == null)
                return BadRequest(new { sucesso = false, mensagem = "Tipo de usuário inválido." });

            try
            {
                var usuarioCriado = await _usuariosAppService.CriarUsuarioAsync(usuario, idPaciente, senha);
                if (usuarioCriado != null)
                {
                    var mensagem = usuario.Tipo == TipoUsuario.Cuidador && !string.IsNullOrWhiteSpace(idPaciente)
                        ? "Usuário criado com sucesso e relacionamento cuidador-paciente estabelecido."
                        : "Usuário criado com sucesso.";
                        
                    return Ok(new { sucesso = true, mensagem, usuario = usuarioCriado });
                }

                return BadRequest(new { sucesso = false, mensagem = "Não foi possível criar o usuário." });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
        }

        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("perfil")]
        public async Task<IActionResult> ObterPerfilUsuario()
        {
            var nomeUsuario = User.FindFirst(ClaimTypes.Name)?.Value; // acessa claim do token
            var usuario = await _usuariosAppService.BuscarDadosUsuario(nomeUsuario);
            if ( usuario == null )
                return NotFound();

            return Ok(usuario);
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpGet("membros-organizacao/{idOrganizacao}")]
        public async Task<IActionResult> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, [FromQuery] string tipoUsuario = null)
        {
            var resultado = await _usuariosAppService.BuscarMembrosOrganizacaoPorTipoUsuario(idOrganizacao, tipoUsuario);
            return Ok(resultado);
        }


        [Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpPut("atualizar")]
        public async Task<IActionResult> AtualizarUsuario([FromBody] UsuarioDto usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Id))
            {
                return BadRequest(new { sucesso = false, mensagem = "ID do usuário é obrigatório para atualização." });
            }

            if (string.IsNullOrWhiteSpace(usuario.NomeUsuario))
            {
                return BadRequest(new { sucesso = false, mensagem = "Nome de usuário é obrigatório." });
            }

            try
            {
                var usuarioAtualizado = await _usuariosAppService.AtualizarUsuarioAsync(usuario);
                if (usuarioAtualizado != null)
                {
                    return Ok(new { sucesso = true, mensagem = "Usuário atualizado com sucesso.", usuario = usuarioAtualizado });
                }
                else
                {
                    return BadRequest(new { sucesso = false, mensagem = "Não foi possível atualizar o usuário." });
                }
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { sucesso = false, mensagem = ex.Message });
            }
        }

        //[Authorize(Policy = Policies.UsuarioSitePolicy)]
        [HttpGet("validar-nome-usuario")]
        public async Task<IActionResult> ValidarNomeUsuario([FromQuery] string nomeUsuario)
        {
            if ( string.IsNullOrWhiteSpace(nomeUsuario) )
            {
                return BadRequest("Nome de usuário é obrigatório.");
            }

            var existe = await _usuariosAppService.ValidarNomeUsuario(nomeUsuario);
            return Ok(new { sucesso = true, existe });
        }

        [Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        [HttpDelete("deletar/{idUsuario}")]
        public async Task<IActionResult> DeletarUsuario([FromRoute] string idUsuario)
        {
            if (string.IsNullOrWhiteSpace(idUsuario))
            {
                return BadRequest("ID do usuário é obrigatório.");
            }

            try
            {
                var sucesso = await _usuariosAppService.DeletarUsuarioAsync(idUsuario);
                if (sucesso)
                {
                    return Ok(sucesso);
                }
                else
                {
                    return NotFound("Usuário não encontrado.");
                }
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
