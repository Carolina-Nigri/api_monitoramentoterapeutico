using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            [FromBody] Usuario usuario,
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
                var usuarioCriado = await _usuariosAppService.CriarUsuarioAsync(usuario, idPaciente);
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


        /// Isso está aqui porque ainda tenho que testar que as politicas de criação de usuario funcionam
        /// no metodo acima

        //[Authorize(Policy = Policies.AdministradorPolicy)]
        //[HttpPost("criar-administrador")]
        //public async Task<IActionResult> CriarAdministrador([FromBody] Usuario usuario)
        //{
        //    usuario.Tipo = TipoUsuario.Administrador;
        //    return await CriarUsuario(usuario);
        //}

        //[Authorize(Policy = Policies.TerapeutaPolicy)]
        //[HttpPost("criar-terapeuta")]
        //public async Task<IActionResult> CriarTerapeuta([FromBody] Usuario usuario)
        //{
        //    usuario.Tipo = TipoUsuario.Terapeuta;
        //    return await CriarUsuario(usuario);
        //}

        //[Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        //[HttpPost("criar-cuidador")]
        //public async Task<IActionResult> CriarCuidador([FromBody] Usuario usuario)
        //{
        //    usuario.Tipo = TipoUsuario.Cuidador;
        //    return await CriarUsuario(usuario);
        //}

        //[Authorize(Policy = Policies.ProfissionalTerapeuticoPolicy)]
        //[HttpPost("criar-assistente")]
        //public async Task<IActionResult> CriarAssistente([FromBody] Usuario usuario)
        //{
        //    usuario.Tipo = TipoUsuario.Assistente;
        //    return await CriarUsuario(usuario);
        //}

        //private async Task<IActionResult> CriarUsuario(Usuario usuario)
        //{
        //    var resultado = await _usuariosAppService.CriarUsuarioAsync(usuario);
        //    if ( resultado )
        //        return Ok(new { sucesso = true });
        //    return BadRequest(new { sucesso = false, mensagem = "Não foi possível criar o usuário." });
        //}
    }
}
