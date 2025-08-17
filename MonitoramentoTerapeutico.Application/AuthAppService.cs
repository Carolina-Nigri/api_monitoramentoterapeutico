using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class AuthAppService(IAuthService authService, IApplicationSettings config) : IAuthAppService
    {
        private readonly IAuthService _authService = authService;
        private readonly IApplicationSettings _config = config;

        public async Task<LoginResponse> AutenticarUsuario(LoginRequest request)
        {
            var usuario = await _authService.AutenticarUsuario(request.NomeUsuario, request.Senha);

            if (usuario == null)
                return null;

            usuario.Senha = null;

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.NomeUsuario),
                new Claim(ClaimTypes.Role, usuario.Tipo)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config.BackEndUrl,
                audience: _config.FrontEndUrl,
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );

            return new LoginResponse
            (
                usuario,
                new JwtSecurityTokenHandler().WriteToken(token)
            );
        }
    }
}
