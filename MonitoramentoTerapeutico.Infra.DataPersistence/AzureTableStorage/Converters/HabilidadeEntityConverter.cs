using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class HabilidadeEntityConverter : ITwoWayConverter<HabilidadeEntity, Habilidade>
    {
        public Habilidade Convert(HabilidadeEntity source)
        {
            return new Habilidade
            {
                Id = source.RowKey,
                Nome = source.Nome,
                Descricao = source.Descricao,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.PartitionKey,
                Nivel = source.Nivel
            };
        }

        public HabilidadeEntity Convert(Habilidade source)
        {
            return new HabilidadeEntity
            {
                PartitionKey = source.ProtocoloId,
                RowKey = source.Id,
                Nome = source.Nome,
                Descricao = source.Descricao,
                CategoriaId = source.CategoriaId,
                Nivel = source.Nivel
            };
        }
    }
}
