using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class OrganizacaoClienteEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Id
        public string RowKey { get; set; } // ClientId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        public string Nome { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty; // hash seguro
        public string AdministradorPrincipalId { get; set; } = string.Empty; // FK para Usuario administrador
        public bool Ativo { get; set; } = true;
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}
