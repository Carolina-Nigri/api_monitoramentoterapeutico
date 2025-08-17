using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthAppService authAppService) : ControllerBase
    {
        private readonly IAuthAppService _authAppService = authAppService;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var response = await _authAppService.AutenticarUsuario(request);
            if (response == null)
                return Unauthorized(new { message = "Credenciais inválidas" });
            return Ok(response);
        }
    }
}
