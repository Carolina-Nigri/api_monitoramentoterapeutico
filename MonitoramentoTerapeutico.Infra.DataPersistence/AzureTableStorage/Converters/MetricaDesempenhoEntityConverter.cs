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
                CategoriaHabilidade = entity.CategoriaHabilidade,
                QuantidadeAcertos = entity.QuantidadeAcertos,
                QuantidadeOportunidades = entity.QuantidadeOportunidades,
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
                CategoriaHabilidade = metrica.CategoriaHabilidade,
                QuantidadeAcertos = metrica.QuantidadeAcertos,
                QuantidadeOportunidades = metrica.QuantidadeOportunidades,
                DataRegistro = metrica.DataRegistro,
                DuracaoSessao = metrica.DuracaoSessao,
                NivelDificuldade = metrica.NivelDificuldade
            };
        }
    }
}