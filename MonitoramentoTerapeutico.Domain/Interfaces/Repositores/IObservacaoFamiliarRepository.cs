using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IObservacaoFamiliarRepository
    {
        Task<string> SalvarObservacao(ObservacaoFamiliar obs);
        Task<bool> AtualizarObservacao(ObservacaoFamiliar obs);
        Task<ObservacaoFamiliar> BuscarPorId(string id);
        Task<List<ObservacaoFamiliar>> BuscarPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null);
        Task<ObservacaoFamiliar> BuscarPorPacienteEData(string pacienteId, DateTime data);
        Task<bool> DeletarObservacao(string id);
    }
}
