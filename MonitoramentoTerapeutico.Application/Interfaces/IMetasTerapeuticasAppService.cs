using MonitoramentoTerapeutico.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IMetasTerapeuticasAppService
    {
        Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeuticaDto meta);
        Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeuticaDto meta);
        Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId);
        Task<List<MetaTerapeuticaDto>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId);
    }
}