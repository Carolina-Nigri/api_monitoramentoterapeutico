using Azure;
using Azure.Data.Tables;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities
{
    public class MetricaDesempenhoEntity : ITableEntity
    {
        public string PartitionKey { get; set; } // Id
        public string RowKey { get; set; } // PacienteId
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string JogoId { get; set; }
        public string CategoriaHabilidade { get; set; }
        public int QuantidadeAcertos { get; set; }
        public int QuantidadeOportunidades { get; set; }
        public DateTime DataRegistro { get; set; }
        public int DuracaoSessao { get; set; }
        public int NivelDificuldade { get; set; }
    }
}