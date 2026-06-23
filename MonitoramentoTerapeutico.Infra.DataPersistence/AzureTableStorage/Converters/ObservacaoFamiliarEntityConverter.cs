using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class ObservacaoFamiliarEntityConverter : ITwoWayConverter<ObservacaoFamiliarEntity, ObservacaoFamiliar>
    {
        public ObservacaoFamiliar Convert(ObservacaoFamiliarEntity source)
        {
            // RowKey é diretamente o UUID
            return new ObservacaoFamiliar
            {
                Id = source.RowKey,
                PacienteId = source.PartitionKey,
                CuidadorId = source.CuidadorId,
                DataObservacao = source.DataObservacao,
                DataCriacao = source.DataCriacao,
                QualidadeSono = source.QualidadeSono,
                Humor = source.Humor,
                Disposicao = source.Disposicao,
                Agressividade = source.Agressividade,
                Sociabilidade = source.Sociabilidade,
                AlimentacaoApetite = source.AlimentacaoApetite,
                SensibilidadeEstimulos = source.SensibilidadeEstimulos,
                AdaptacaoMudancas = source.AdaptacaoMudancas,
                ObservacaoNarrativa = source.ObservacaoNarrativa,
                DataUltimaAtualizacao = source.DataUltimaAtualizacao
            };
        }

        public ObservacaoFamiliarEntity Convert(ObservacaoFamiliar source)
        {
            // RowKey é gerado como UUID se não existir
            var uuid = string.IsNullOrEmpty(source.Id) ? Guid.NewGuid().ToString() : source.Id;

            return new ObservacaoFamiliarEntity
            {
                PartitionKey = source.PacienteId,
                RowKey = uuid,
                CuidadorId = source.CuidadorId,
                DataObservacao = source.DataObservacao,
                DataCriacao = source.DataCriacao,
                QualidadeSono = source.QualidadeSono,
                Humor = source.Humor,
                Disposicao = source.Disposicao,
                Agressividade = source.Agressividade,
                Sociabilidade = source.Sociabilidade,
                AlimentacaoApetite = source.AlimentacaoApetite,
                SensibilidadeEstimulos = source.SensibilidadeEstimulos,
                AdaptacaoMudancas = source.AdaptacaoMudancas,
                ObservacaoNarrativa = source.ObservacaoNarrativa,
                DataUltimaAtualizacao = source.DataUltimaAtualizacao
            };
        }
    }
}
