using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class ObservacaoFamiliar
    {
        // ID transitório (extraído do RowKey): {yyyy-MM-dd}_{CuidadorId}_{UUID}
        // Ou gerado se novo registro (será incorporado ao RowKey pelo converter)
        public string Id { get; set; }
        public string PacienteId { get; set; }
        public string CuidadorId { get; set; }

        // Data que o familiar está relatando (pode ser passada, hoje, etc)
        public DateTime DataObservacao { get; set; }

        // Quando foi registrada no sistema
        public DateTime DataCriacao { get; set; }

        // Escalas (1-5) - TODAS OPCIONAIS (null = não preenchido)
        public int? QualidadeSono { get; set; }
        public int? Humor { get; set; }
        public int? Disposicao { get; set; }
        public int? Agressividade { get; set; }
        public int? Sociabilidade { get; set; }
        public int? AlimentacaoApetite { get; set; }
        public int? SensibilidadeEstimulos { get; set; }
        public int? AdaptacaoMudancas { get; set; }

        // Observação narrativa - OPCIONAL
        public string ObservacaoNarrativa { get; set; }

        // Histórico (para auditoria)
        public DateTime? DataUltimaAtualizacao { get; set; }
    }
}
