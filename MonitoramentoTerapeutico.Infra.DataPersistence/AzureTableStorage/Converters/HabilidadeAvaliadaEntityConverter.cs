using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class HabilidadeAvaliadaEntityConverter : ITwoWayConverter<HabilidadeAvaliadaEntity, HabilidadeAvaliada>
    {
        public HabilidadeAvaliada Convert(HabilidadeAvaliadaEntity source)
        {
            return new HabilidadeAvaliada
            {
                SessaoId = source.PartitionKey,
                HabilidadeId = source.RowKey,
                PacienteId = source.PacienteId,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                Acertos = source.Acertos,
                Oportunidades = source.Oportunidades,
                DataHora = source.DataHora
            };
        }

        public HabilidadeAvaliadaEntity Convert(HabilidadeAvaliada source)
        {
            return new HabilidadeAvaliadaEntity
            {
                PartitionKey = source.SessaoId,
                RowKey = source.HabilidadeId,
                PacienteId = source.PacienteId,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                Acertos = source.Acertos,
                Oportunidades = source.Oportunidades,
                DataHora = source.DataHora
            };
        }
    }
}
