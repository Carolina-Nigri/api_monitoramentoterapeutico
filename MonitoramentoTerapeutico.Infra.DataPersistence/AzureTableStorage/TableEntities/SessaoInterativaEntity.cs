using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class SessaoInterativaEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Id
        public string RowKey { get; set; } // PacienteId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string UsuarioId { get; set; }
        public string ProtocoloIds { get; set; } // JSON array: "[\"id1\",\"id2\"]"
        public DateTime DataHora { get; set; }
    }
}
