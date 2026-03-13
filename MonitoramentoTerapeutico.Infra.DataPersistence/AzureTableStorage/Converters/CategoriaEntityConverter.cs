using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class CategoriaEntityConverter : ITwoWayConverter<CategoriaEntity, Categoria>
    {
        public Categoria Convert(CategoriaEntity source)
        {
            return new Categoria
            {
                Id = source.RowKey,
                Nome = source.Nome,
                ProtocoloId = source.ProtocoloId,
                DataCriacao = source.DataCriacao
            };
        }

        public CategoriaEntity Convert(Categoria source)
        {
            return new CategoriaEntity
            {
                PartitionKey = source.ProtocoloId,
                RowKey = source.Id,
                Nome = source.Nome,
                ProtocoloId = source.ProtocoloId,
                DataCriacao = source.DataCriacao
            };
        }
    }
}
