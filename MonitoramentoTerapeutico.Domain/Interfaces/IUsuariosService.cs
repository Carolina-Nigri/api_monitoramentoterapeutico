using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IUsuariosService
    {
        Task<bool> CriarUsuarioAsync(Usuario usuario);
        Task<List<Usuario>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta);
        Task<Usuario> BuscarDadosUsuario(string nomeUsuario);
        Task<List<Usuario>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario);
    }
}
