using MonitoramentoTerapeutico.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IMetricasDesempenhoAppService
    {
        Task<string> CriarMetricaDesempenho(MetricaDesempenhoDto metrica);
        Task<List<MetricaDesempenhoDto>> ListarMetricasDesempenhoPorPaciente(string pacienteId);
    }
}