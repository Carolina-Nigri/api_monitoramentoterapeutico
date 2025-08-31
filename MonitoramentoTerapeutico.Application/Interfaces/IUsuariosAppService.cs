using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IUsuariosAppService
    {
        Task<bool> CriarUsuarioAsync(Usuario usuario);
        Task<List<UsuarioDto>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta);
        Task<UsuarioDto> BuscarDadosUsuario(string nomeUsuario);
        Task<List<UsuarioDto>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario);
    }
}
