using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IUsuariosAppService
    {
        Task<bool> CriarUsuarioAsync(Usuario usuario);
        Task<List<Usuario>> BuscarListaCuidadoresPorTerapeuta(string idTerapeuta);
    }
}
