using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Interfaces;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Application
{
    public class AuthAppService(IAuthService authService, 
        IApplicationSettings config,
        IMapper mapper) : IAuthAppService
    {
        private readonly IAuthService _authService = authService;
        private readonly IApplicationSettings _config = config;
        private readonly IMapper _mapper = mapper;

        public async Task<OAuthTokenResponse> AutenticarUsuario(string nomeUsuario, string senha)
        {
            var usuario = await _authService.AutenticarUsuario(nomeUsuario, HashUtils.GerarHashSha256(senha));

            if (usuario == null)
                return null;

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, usuario.NomeUsuario),
                new Claim(ClaimTypes.Role, usuario.Tipo),
                new Claim(GruposToken.GrupoClaimName, GruposToken.Usuario)
            };

            var token = CriarTokenPorClaims(claims);

            return new OAuthTokenResponse
            {
                AccessToken = token,
                ExpiresIn = 1800 // 30 minutos
            };
        }

        public async Task<OAuthTokenResponse> ObterTokenCliente(string clientId, string clientSecret)
        {
            var cliente = await _authService.AutenticarOrganizacaoCliente(clientId, HashUtils.GerarHashSha256(clientSecret));

            if ( cliente == null )
                return null;

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, clientId),
                new Claim(GruposToken.GrupoClaimName, GruposToken.Cliente)
            };

            var token = CriarTokenPorClaims(claims);

            return new OAuthTokenResponse
            {
                AccessToken = token,
                ExpiresIn = 1800 // 30 minutos
            };
        }

        private string CriarTokenPorClaims(Claim[] claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _config.BackEndUrl,
                audience: AudienceToken.GenericAudience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
