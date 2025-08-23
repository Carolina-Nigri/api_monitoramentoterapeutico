using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Net.Mime;
using System.Security.Claims;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/usuarios")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class UsuariosController(
        IUsuariosAppService usuariosAppService,
        IApplicationLogger logger) : ControllerBase
    {
        private readonly IUsuariosAppService _usuariosAppService = usuariosAppService;
        private readonly IApplicationLogger _logger = logger;

        [HttpPost("criar-usuario")]
        public async Task<IActionResult> CriarUsuario([FromBody] Usuario usuario)
        {
            var resultado = await _usuariosAppService.CriarUsuarioAsync(usuario);
            if (resultado)
                return Ok(new { sucesso = true });
            return BadRequest(new { sucesso = false, mensagem = "Não foi possível criar o usuário." });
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
    }
}
