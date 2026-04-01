using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Collections.Generic;
using System.Text.Json;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class ObservacaoFamiliarEntityConverter : ITwoWayConverter<ObservacaoFamiliarEntity, ObservacaoFamiliar>
    {
        public ObservacaoFamiliar Convert(ObservacaoFamiliarEntity source)
        {
            var progressoMetas = string.IsNullOrEmpty(source.ProgressoMetas) 
                ? new Dictionary<string, string>()
                : JsonSerializer.Deserialize<Dictionary<string, string>>(source.ProgressoMetas) ?? new Dictionary<string, string>();

            return new ObservacaoFamiliar
            {
                Id = source.Id,
                PacienteId = source.PartitionKey,
                CuidadorId = source.CuidadorId,
                DataObservacao = source.DataObservacao,
                DataCriacao = source.DataCriacao,
                QualidadeSono = string.IsNullOrEmpty(source.QualidadeSono) ? null : int.Parse(source.QualidadeSono),
                Humor = string.IsNullOrEmpty(source.Humor) ? null : int.Parse(source.Humor),
                Disposicao = string.IsNullOrEmpty(source.Disposicao) ? null : int.Parse(source.Disposicao),
                Agressividade = string.IsNullOrEmpty(source.Agressividade) ? null : int.Parse(source.Agressividade),
                Sociabilidade = string.IsNullOrEmpty(source.Sociabilidade) ? null : int.Parse(source.Sociabilidade),
                ObservacaoNarrativa = source.ObservacaoNarrativa,
                ProgressoMetas = source.ProgressoMetas,
                DataUltimaAtualizacao = source.DataUltimaAtualizacao
            };
        }

        public ObservacaoFamiliarEntity Convert(ObservacaoFamiliar source)
        {
            var progressoMetasJson = source.ProgressoMetas ?? JsonSerializer.Serialize(new Dictionary<string, string>());

            return new ObservacaoFamiliarEntity
            {
                Id = source.Id,
                PartitionKey = source.PacienteId,
                RowKey = $"{source.DataObservacao:yyyy-MM-dd}_{source.CuidadorId}",
                CuidadorId = source.CuidadorId,
                DataObservacao = source.DataObservacao,
                DataCriacao = source.DataCriacao,
                QualidadeSono = source.QualidadeSono?.ToString(),
                Humor = source.Humor?.ToString(),
                Disposicao = source.Disposicao?.ToString(),
                Agressividade = source.Agressividade?.ToString(),
                Sociabilidade = source.Sociabilidade?.ToString(),
                ObservacaoNarrativa = source.ObservacaoNarrativa,
                ProgressoMetas = progressoMetasJson,
                DataUltimaAtualizacao = source.DataUltimaAtualizacao
            };
        }
    }
}
