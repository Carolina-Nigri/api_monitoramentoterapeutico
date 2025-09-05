using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IMetasTerapeuticasAppService
    {
        Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeutica meta);
        Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId);
        Task<List<MetaTerapeuticaDto>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId);
    }
}