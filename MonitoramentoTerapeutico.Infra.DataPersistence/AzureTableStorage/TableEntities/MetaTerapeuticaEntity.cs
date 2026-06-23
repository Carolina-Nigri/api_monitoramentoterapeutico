using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class MetaTerapeuticaEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Id
        public string RowKey { get; set; } // PacienteId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string CategoriaId { get; set; }
        public string ProtocoloId { get; set; }
        public string HabilidadeId { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int Objetivo { get; set; }
        public int? Progresso { get; set; }
    }
}