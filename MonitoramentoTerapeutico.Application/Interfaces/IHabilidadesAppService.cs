using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IHabilidadesAppService
    {
        Task<List<Habilidade>> BuscarListaHabilidades();
        Task<List<string>> ListarCategoriasHabilidades();
    }
}
