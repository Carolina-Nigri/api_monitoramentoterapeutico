using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IMetricasDesempenhoAppService
    {
        Task<bool> CriarMetricaDesempenho(MetricaDesempenho metrica);
        Task<List<MetricaDesempenhoDto>> ListarMetricasDesempenhoPorPaciente(string pacienteId);
    }
}