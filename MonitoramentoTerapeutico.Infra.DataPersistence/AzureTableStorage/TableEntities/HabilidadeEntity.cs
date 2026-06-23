using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class HabilidadeEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // ProtocoloId
        public string RowKey { get; set; } // Id
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string CategoriaId { get; set; }
        public int Nivel { get; set; }
    }
}
