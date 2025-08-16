using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IConfiguration config) : ControllerBase
    {
        private readonly IConfiguration _config = config;

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // 1. Validar usuário (exemplo estático, mas use banco de dados)
            if ( request.Username != "admin" || request.Password != "123" )
                return Unauthorized(new { message = "Credenciais inválidas" });

            // 2. Criar claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, request.Username),
                new Claim(ClaimTypes.Role, "admin")
            };

            // 3. Criar chave e credenciais
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["AppConfiguration:JwtKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Gerar token
            var token = new JwtSecurityToken(
                issuer: _config["AppConfiguration:BackEndUrl"],
                audience: _config["AppConfiguration:FrontEndUrl"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(2),   
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                usuario = new
                {
                    nome_usuario = request.Username,
                    tipo = "admin"
                }
            });
        }
    }

    public record LoginRequest(
        [property: JsonPropertyName("nome_usuario")] string Username,
        [property: JsonPropertyName("senha")] string Password
    );

}
