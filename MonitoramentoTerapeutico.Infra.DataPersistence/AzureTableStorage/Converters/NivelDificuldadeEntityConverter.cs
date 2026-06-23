using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class NivelDificuldadeEntityConverter : ITwoWayConverter<NivelDificuldadeEntity, NivelDificuldade>
    {
        public NivelDificuldade Convert(NivelDificuldadeEntity source)
        {
            return new NivelDificuldade
            {
                PacienteId = source.PartitionKey,
                CategoriaId = source.RowKey,
                ProtocoloId = source.ProtocoloId,
                Nivel = source.Nivel
            };
        }

        public NivelDificuldadeEntity Convert(NivelDificuldade source)
        {
            return new NivelDificuldadeEntity
            {
                PartitionKey = source.PacienteId,
                RowKey = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                Nivel = source.Nivel
            };
        }
    }
}