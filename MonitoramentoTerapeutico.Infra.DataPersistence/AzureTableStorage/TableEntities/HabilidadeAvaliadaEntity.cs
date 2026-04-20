using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class HabilidadeAvaliadaEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // SessaoId
        public string RowKey { get; set; } // HabilidadeId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string PacienteId { get; set; }
        public string CategoriaId { get; set; }
        public string ProtocoloId { get; set; }
        public int Oportunidades { get; set; }
        public int Acertos { get; set; }
        public DateTime DataHora { get; set; }
        
        // Novos campos para avaliação detalhada
        public string NivelSuporte { get; set; } // JSON array
        public string TipoReforco { get; set; } // JSON array
        public string ComportamentoObservado { get; set; }
        public string Generalizacao { get; set; }
        public string RecursoTerapeuticoId { get; set; }
    }
}
