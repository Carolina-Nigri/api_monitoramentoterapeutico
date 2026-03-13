using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class ProtocoloIntervencaoEntityConverter : ITwoWayConverter<ProtocoloIntervencaoEntity, ProtocoloIntervencao>
    {
        public ProtocoloIntervencao Convert(ProtocoloIntervencaoEntity source)
        {
            return new ProtocoloIntervencao
            {
                Id = source.RowKey,
                Nome = source.Nome,
                DataCriacao = source.DataCriacao
            };
        }

        public ProtocoloIntervencaoEntity Convert(ProtocoloIntervencao source)
        {
            return new ProtocoloIntervencaoEntity
            {
                PartitionKey = "ProtocoloIntervencao",
                RowKey = source.Id,
                Nome = source.Nome,
                DataCriacao = source.DataCriacao
            };
        }
    }
}
