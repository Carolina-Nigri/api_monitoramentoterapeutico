using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class CategoriaEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // ProtocoloId
        public string RowKey { get; set; } // Id
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string Nome { get; set; }
        public System.DateTime DataCriacao { get; set; }
    }
}
