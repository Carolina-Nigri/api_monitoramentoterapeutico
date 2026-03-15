using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class MetricaDesempenhoEntityConverter : ITwoWayConverter<MetricaDesempenhoEntity, MetricaDesempenho>
    {
        public MetricaDesempenho Convert(MetricaDesempenhoEntity entity)
        {
            if (entity == null)
                return null;

            return new MetricaDesempenho
            {
                Id = entity.PartitionKey,
                PacienteId = entity.RowKey,
                JogoId = entity.JogoId,
                CategoriaId = entity.CategoriaId,
                ProtocoloId = entity.ProtocoloId,
                Acertos = entity.Acertos,
                Oportunidades = entity.Oportunidades,
                DataRegistro = entity.DataRegistro,
                DuracaoSessao = entity.DuracaoSessao,
                NivelDificuldade = entity.NivelDificuldade
            };
        }

        public MetricaDesempenhoEntity Convert(MetricaDesempenho metrica)
        {
            if (metrica == null)
                return null;

            return new MetricaDesempenhoEntity
            {
                PartitionKey = metrica.Id,
                RowKey = metrica.PacienteId,
                JogoId = metrica.JogoId,
                CategoriaId = metrica.CategoriaId,
                ProtocoloId = metrica.ProtocoloId,
                Acertos = metrica.Acertos,
                Oportunidades = metrica.Oportunidades,
                DataRegistro = metrica.DataRegistro,
                DuracaoSessao = metrica.DuracaoSessao,
                NivelDificuldade = metrica.NivelDificuldade
            };
        }
    }
}