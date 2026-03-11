using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IUsuariosService
    {
        Task<Usuario> CriarUsuarioAsync(Usuario usuario, string idPaciente);
        Task<Usuario> AtualizarUsuarioAsync(Usuario usuario);
        Task<bool> DeletarUsuarioAsync(string idUsuario);
        Task<List<Usuario>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta);
        Task<Usuario> BuscarDadosUsuario(string nomeUsuario);
        Task<List<Usuario>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario);
        Task<List<Usuario>> BuscarUsuariosPorListaDeIds(List<string> usuarioIds);
        Task<bool> ValidarNomeUsuarioAsync(string nomeUsuario);
    }
}
