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
                Id = source.PartitionKey,
                Categoria = source.RowKey,
                Nome = source.Nome,
                Descricao = source.Descricao,
                Nivel = source.Nivel
            };
        }

        public HabilidadeEntity Convert(Habilidade source)
        {
            return new HabilidadeEntity
            {
                PartitionKey = source.Id,
                RowKey = source.Categoria,
                Nome = source.Nome,
                Descricao = source.Descricao,
                Nivel = source.Nivel
            };
        }
    }
}
