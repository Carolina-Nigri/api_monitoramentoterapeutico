using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(
        IAuthAppService authAppService,
        IApplicationLogger logger) : ControllerBase
    {
        private readonly IAuthAppService _authAppService = authAppService;
        private readonly IApplicationLogger _logger = logger;

        [Authorize(Policy = Policies.ClienteApiPolicy)]
        [HttpPost("login-paciente")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> LoginJogoPaciente([FromForm] string username, [FromForm] string password)
        {
            _logger.RegistrarEvento("LoginPacienteRequest", new System.Collections.Generic.Dictionary<string, string>
            {
                { "username", username ?? "N/A" }
            });
            return Ok();
        }

        [HttpPost("token")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> Token([FromForm] TokenRequestForm form)
        {
            _logger.RegistrarEvento("TokenRequest", new System.Collections.Generic.Dictionary<string, string>
            {
                { "grant_type", form.GrantType },
                { "client_id", form.ClientId ?? "N/A" },
                { "username", form.Username ?? "N/A" }
            });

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
