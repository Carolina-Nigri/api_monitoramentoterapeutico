using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IMetricasDesempenhoRepository
    {
        Task<bool> CriarMetricaDesempenhoAsync(MetricaDesempenho metrica);
        Task<List<MetricaDesempenho>> ListarMetricasDesempenhoPorPacienteAsync(string pacienteId);
        Task<bool> DeletarTodasMetricasPorPacienteAsync(string pacienteId);
    }
}