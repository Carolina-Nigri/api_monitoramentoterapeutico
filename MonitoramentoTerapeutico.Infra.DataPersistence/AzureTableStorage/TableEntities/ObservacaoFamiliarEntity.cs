using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class ObservacaoFamiliarEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // PacienteId
        public string RowKey { get; set; } // DataObservacao_CuidadorId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Dados
        public string Id { get; set; }
        public string CuidadorId { get; set; }
        public DateTime DataObservacao { get; set; }
        public DateTime DataCriacao { get; set; }

        // Escalas (nullable)
        public string QualidadeSono { get; set; } // Armazenar como string "1", "2", null
        public string Humor { get; set; }
        public string Disposicao { get; set; }
        public string Agressividade { get; set; }
        public string Sociabilidade { get; set; }

        // Narrativa e Metas
        public string ObservacaoNarrativa { get; set; }
        public string ProgressoMetas { get; set; } // JSON serializado

        public DateTime? DataUltimaAtualizacao { get; set; }
    }
}
