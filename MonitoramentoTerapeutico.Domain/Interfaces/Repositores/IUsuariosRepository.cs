using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IUsuariosRepository
    {
        Task<bool> CriarUsuarioAsync(Usuario usuario);
        Task<bool> AtualizarUsuarioAsync(Usuario usuario);
        Task<bool> DeletarUsuarioAsync(string idUsuario);
        Task<List<Usuario>> BsucarListaCuidadoresPorTerapeuta(string idTerapeuta);
        Task<Usuario> BuscarUsuarioPorNomeUsuario(string nomeUsuario);
        Task<List<Usuario>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario);
        Task<List<Usuario>> BuscarUsuariosPorListaDeIds(List<string> usuarioIds);
        Task<bool> ValidarNomeUsuarioAsync(string nomeUsuario);
    }
}
