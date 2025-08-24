using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthAppService authAppService) : ControllerBase
    {
        private readonly IAuthAppService _authAppService = authAppService;

        [Authorize(Policy = Policies.ClienteApiPolicy)]
        [HttpPost("login-paciente")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> LoginJogoPaciente([FromForm] string username, [FromForm] string password)
        {
            return Ok();
        }

        [HttpPost("token")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> Token([FromForm] TokenRequestForm form)
        {
            if ( form.GrantType == "client_credentials" )
            {
                return await TokenCliente(form);
            }
            else if ( form.GrantType == "password" )
            {
                return await TokenUsuario(form);
            }
            else
            {
                return BadRequest(new { error = "unsupported_grant_type" });
            }
        }

        private async Task<IActionResult> TokenCliente(TokenRequestForm form)
        {
            var response = await _authAppService.ObterTokenCliente(form.ClientId, form.ClientSecret);

            if ( response == null )
                return Unauthorized(new { error = "invalid_client" });

            return Ok(response);
        }

        private async Task<IActionResult> TokenUsuario(TokenRequestForm form)
        {
            var response = await _authAppService.AutenticarUsuario(form.Username, form.Password);

            if ( response == null )
                return Unauthorized(new { error = "invalid_user" });

            return Ok(response);
        }
    }
}
