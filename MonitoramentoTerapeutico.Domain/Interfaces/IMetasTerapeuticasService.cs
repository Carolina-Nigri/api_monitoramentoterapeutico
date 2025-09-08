using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IMetasTerapeuticasService
    {
        Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId);
        Task<List<MetaTerapeutica>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId);
        Task<bool> ValidarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> DeletarTodasMetasTerapeuticasPorPacienteAsync(string pacienteId);
    }
}