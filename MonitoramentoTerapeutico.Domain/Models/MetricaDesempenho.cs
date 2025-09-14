using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class MetricaDesempenho
    {
        public string Id { get; set; }
        public string PacienteId { get; set; }
        public string JogoId { get; set; }
        public string CategoriaHabilidade { get; set; }
        public int Acertos { get; set; }
        public int Oportunidades { get; set; }
        public DateTime DataRegistro { get; set; }
        public int DuracaoSessao { get; set; } // em segundos
        public int NivelDificuldade { get; set; }
    }
}