using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class MetaTerapeuticaEntityConverter : ITwoWayConverter<MetaTerapeuticaEntity, MetaTerapeutica>
    {
        public MetaTerapeutica Convert(MetaTerapeuticaEntity source)
        {
            return new MetaTerapeutica
            {
                Id = source.PartitionKey,
                PacienteId = source.RowKey,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                HabilidadeId = source.HabilidadeId,
                Descricao = source.Descricao,
                DataInicio = source.DataInicio,
                DataConclusao = source.DataConclusao,
                Objetivo = source.Objetivo,
                Progresso = source.Progresso
            };
        }

        public MetaTerapeuticaEntity Convert(MetaTerapeutica source)
        {
            return new MetaTerapeuticaEntity
            {
                PartitionKey = source.Id,
                RowKey = source.PacienteId,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                HabilidadeId = source.HabilidadeId,
                Descricao = source.Descricao,
                DataInicio = source.DataInicio,
                DataConclusao = source.DataConclusao,
                Objetivo = source.Objetivo,
                Progresso = source.Progresso
            };
        }
    }
}