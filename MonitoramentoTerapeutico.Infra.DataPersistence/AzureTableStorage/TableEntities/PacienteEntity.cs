using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class PacienteEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Id
        public string RowKey { get; set; } // TerapeutaId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string Nome { get; set; }
        public string DataNascimento { get; set; }
        public string Diagnostico { get; set; }
        public string Observacoes { get; set; }
        public string NomeUsuario { get; set; }
        public string SenhaJogo { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }
        public bool UsarJogosDigitais { get; set; }
    }
}
