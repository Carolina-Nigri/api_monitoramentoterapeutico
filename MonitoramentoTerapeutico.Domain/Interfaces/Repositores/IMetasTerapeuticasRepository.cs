using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IMetasTerapeuticasRepository
    {
        Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId);
        Task<MetaTerapeutica> ObterMetaTerapeuticaPorIdAsync(string id, string pacienteId);
        Task<List<MetaTerapeutica>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId);
    }
}