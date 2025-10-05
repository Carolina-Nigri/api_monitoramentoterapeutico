using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IMetricasDesempenhoService
    {
        Task<string> CriarMetricaDesempenho(MetricaDesempenho metrica);
        Task<List<MetricaDesempenho>> ListarMetricasDesempenhoPorPaciente(string pacienteId);
        Task<bool> DeletarTodasMetricasPorPaciente(string pacienteId);
    }
}