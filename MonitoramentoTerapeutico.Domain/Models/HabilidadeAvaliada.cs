using System;
using System.Collections.Generic;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class HabilidadeAvaliada
    {
        public string SessaoId { get; set; }
        public string HabilidadeId { get; set; }
        public string PacienteId { get; set; }
        public string CategoriaId { get; set; }
        public string ProtocoloId { get; set; }
        public int Oportunidades { get; set; }
        public int Acertos { get; set; }
        public DateTime DataHora { get; set; }
        
        // Novos campos para avaliação detalhada
        public List<string> NivelSuporte { get; set; } = new List<string>();
        public List<string> TipoReforco { get; set; } = new List<string>();
        public string ComportamentoObservado { get; set; }
        public string Generalizacao { get; set; }
        public string RecursoTerapeuticoId { get; set; }
    }
}
