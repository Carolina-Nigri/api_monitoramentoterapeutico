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

        public async Task<string> CriarMetricaDesempenho(MetricaDesempenho metrica)
        {
            if (metrica == null)
                return "Erro - Métrica está vazia";

            if (string.IsNullOrWhiteSpace(metrica.PacienteId))
                return "Erro - Id do paciente faltante";

            if (string.IsNullOrWhiteSpace(metrica.JogoId) &&
                string.IsNullOrWhiteSpace(metrica.CategoriaHabilidade) )
                return "Erro - Métrica precisa ter id do jogo ou da categoria";

            if (metrica.Acertos < 0 || metrica.Oportunidades <= 0)
                return "Erro - Quantidade de oportunidades ou de acertos menor que 0";

            if (metrica.Acertos > metrica.Oportunidades)
                return "Erro - Quantidade de acertos maior que a de oportunidades";

            if (metrica.DuracaoSessao < 0)
                return "Erro - Duração da sessão menor que 0";

            return await _repository.CriarMetricaDesempenhoAsync(metrica) ? null : "Erro - Não foi possível criar métrica";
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