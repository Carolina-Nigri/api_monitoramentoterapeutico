using MonitoramentoTerapeutico.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IObservacaoFamiliarAppService
    {
        Task<ObservacaoFamiliarDTO> SubmeterObservacao(SubmeterObservacaoDTO dto, string cuidadorId);
        Task<ObservacaoFamiliarDTO> AtualizarObservacao(string id, SubmeterObservacaoDTO dto, string cuidadorId);
        Task<ObservacaoFamiliarDTO> BuscarPorId(string id);
        Task<List<ObservacaoFamiliarDTO>> ListarObservacoesPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null);
        Task<ObservacaoFamiliarDTO> BuscarPorPacienteEData(string pacienteId, DateTime data);
        Task<bool> DeletarObservacao(string id, string cuidadorId);
    }
}
