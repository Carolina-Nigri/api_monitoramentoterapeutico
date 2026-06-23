using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class NivelDificuldadeEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // PacienteId
        public string RowKey { get; set; } // CategoriaId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string ProtocoloId { get; set; }
        public int Nivel { get; set; }
    }
}