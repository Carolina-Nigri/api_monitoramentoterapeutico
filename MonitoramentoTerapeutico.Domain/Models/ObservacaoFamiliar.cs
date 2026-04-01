using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class ObservacaoFamiliar
    {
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

        // Observação narrativa - OPCIONAL
        public string ObservacaoNarrativa { get; set; }

        // Progresso metas - OPCIONAL
        // JSON: {"meta_1": "sim", "meta_2": "parcial", "meta_3": null}
        public string ProgressoMetas { get; set; }

        // Histórico (para auditoria)
        public DateTime? DataUltimaAtualizacao { get; set; }

        public ObservacaoFamiliar()
        {
            Id = Guid.NewGuid().ToString();
            DataCriacao = DateTime.UtcNow;
        }
    }
}
