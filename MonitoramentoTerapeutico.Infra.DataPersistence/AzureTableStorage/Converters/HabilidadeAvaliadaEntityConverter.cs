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
                PacienteId = source.PartitionKey,
                HabilidadeId = source.RowKey,
                SessaoId = source.SessaoId,
                Acertos = source.Acertos,
                Oportunidades = source.Oportunidades,
                DataHora = source.DataHora
            };
        }

        public HabilidadeAvaliadaEntity Convert(HabilidadeAvaliada source)
        {
            return new HabilidadeAvaliadaEntity
            {
                PartitionKey = source.PacienteId,
                RowKey = source.HabilidadeId,
                SessaoId = source.SessaoId,
                Acertos = source.Acertos,
                Oportunidades = source.Oportunidades,
                DataHora = source.DataHora
            };
        }
    }
}
