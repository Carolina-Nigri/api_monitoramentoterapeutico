using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class CuidadorPacienteEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Id Cuidador
        public string RowKey { get; set; } // Id Paciente
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
