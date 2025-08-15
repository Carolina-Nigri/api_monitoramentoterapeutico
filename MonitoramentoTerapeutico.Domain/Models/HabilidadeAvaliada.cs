using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class HabilidadeAvaliada
    {
        public string PacienteId { get; set; }
        public string HabilidadeId { get; set; }
        public string SessaoId { get; set; }
        public int Oportunidades { get; set; }
        public int Acertos { get; set; }
        public DateTime DataHora { get; set; }
    }
}
