using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IHabilidadesService
    {
        Task<List<Habilidade>> BuscarListaHabilidades();
        Task<List<string>> ListarCategoriasHabilidades();
        Task<bool> DeletarTodasHabilidadesAvaliadasPorPacienteAsync(string pacienteId);
    }
}
