using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class MetricasDesempenhoService : IMetricasDesempenhoService
    {
        private readonly IMetricasDesempenhoRepository _repository;

        public MetricasDesempenhoService(IMetricasDesempenhoRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> CriarMetricaDesempenho(MetricaDesempenho metrica)
        {
            if (metrica == null)
                return false;

            if (string.IsNullOrWhiteSpace(metrica.PacienteId) ||
                (string.IsNullOrWhiteSpace(metrica.JogoId) &&
                string.IsNullOrWhiteSpace(metrica.CategoriaHabilidade)))
                return false;

            if (metrica.QuantidadeAcertos < 0 || metrica.QuantidadeOportunidades <= 0)
                return false;

            if (metrica.QuantidadeAcertos > metrica.QuantidadeOportunidades)
                return false;

            if (metrica.DuracaoSessao < 0)
                return false;

            return await _repository.CriarMetricaDesempenhoAsync(metrica);
        }

        public async Task<List<MetricaDesempenho>> ListarMetricasDesempenhoPorPaciente(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return new List<MetricaDesempenho>();

            return await _repository.ListarMetricasDesempenhoPorPacienteAsync(pacienteId);
        }

        public async Task<bool> DeletarTodasMetricasPorPaciente(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return false;

            return await _repository.DeletarTodasMetricasPorPacienteAsync(pacienteId);
        }
    }
}