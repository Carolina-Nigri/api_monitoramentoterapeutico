using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class UsuariosAppService(IUsuariosService usuariosService) : IUsuariosAppService
    {
        private readonly IUsuariosService _usuariosService = usuariosService;

        public async Task<bool> CriarUsuarioAsync(Usuario usuario)
        {
            var senha = $"{usuario.NomeUsuario}@123";
            usuario.Id = Guid.NewGuid().ToString();
            usuario.Senha = GerarHashSha256(senha);
            usuario.DataCriacao = DateTime.UtcNow;
            usuario.Ativo = true;
            return await _usuariosService.CriarUsuarioAsync(usuario);
        }
        public async Task<List<Usuario>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta)
        {
            return await _usuariosService.BuscarListaCuidadoresPorTerapeuta(idTerapeuta);
        }

        private static string GerarHashSha256(string senha)
        {
            var bytes = Encoding.UTF8.GetBytes(senha);
            var hash = SHA256.HashData(bytes);
            var sb = new StringBuilder();
            foreach ( var b in hash )
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
