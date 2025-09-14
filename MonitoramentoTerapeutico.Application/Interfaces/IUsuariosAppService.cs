using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IUsuariosAppService
    {
        Task<UsuarioDto> CriarUsuarioAsync(Usuario usuario, string idPaciente);
        Task<UsuarioDto> AtualizarUsuarioAsync(Usuario usuario);
        Task<List<UsuarioDto>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta);
        Task<UsuarioDto> BuscarDadosUsuario(string nomeUsuario);
        Task<List<UsuarioDto>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario);
        Task<bool> ValidarNomeUsuario(string nomeUsuario);
    }
}
