using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class ObservacaoFamiliarEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // PacienteId
        public string RowKey { get; set; } // UUID
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Dados
        public string CuidadorId { get; set; }
        public DateTime DataObservacao { get; set; }
        public DateTime DataCriacao { get; set; }

        // Escalas (1-5, nullable)
        public int? QualidadeSono { get; set; }
        public int? Humor { get; set; }
        public int? Disposicao { get; set; }
        public int? Agressividade { get; set; }
        public int? Sociabilidade { get; set; }
        public int? AlimentacaoApetite { get; set; }
        public int? SensibilidadeEstimulos { get; set; }
        public int? AdaptacaoMudancas { get; set; }

        // Narrativa
        public string ObservacaoNarrativa { get; set; }

        public DateTime? DataUltimaAtualizacao { get; set; }
    }
}
