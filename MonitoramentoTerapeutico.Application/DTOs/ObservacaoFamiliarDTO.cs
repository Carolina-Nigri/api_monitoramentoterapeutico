using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class ObservacaoFamiliarDTO
    {
        [JsonPropertyName("id")]
        [JsonInclude]
        public string Id { get; set; }

        [JsonPropertyName("paciente_id")]
        [JsonInclude]
        public string PacienteId { get; set; }

        [JsonPropertyName("cuidador_id")]
        [JsonInclude]
        public string CuidadorId { get; set; }

        [JsonPropertyName("cuidador_nome")]
        [JsonInclude]
        public string CuidadorNome { get; set; }

        [JsonPropertyName("data_observacao")]
        [JsonInclude]
        public DateTime DataObservacao { get; set; }

        [JsonPropertyName("data_criacao")]
        [JsonInclude]
        public DateTime DataCriacao { get; set; }

        [JsonPropertyName("qualidade_sono")]
        [JsonInclude]
        public int? QualidadeSono { get; set; }

        [JsonPropertyName("humor")]
        [JsonInclude]
        public int? Humor { get; set; }

        [JsonPropertyName("disposicao")]
        [JsonInclude]
        public int? Disposicao { get; set; }

        [JsonPropertyName("agressividade")]
        [JsonInclude]
        public int? Agressividade { get; set; }

        [JsonPropertyName("sociabilidade")]
        [JsonInclude]
        public int? Sociabilidade { get; set; }

        [JsonPropertyName("observacao_narrativa")]
        [JsonInclude]
        public string ObservacaoNarrativa { get; set; }

        [JsonPropertyName("progresso_metas")]
        [JsonInclude]
        public Dictionary<string, string> ProgressoMetas { get; set; }

        [JsonPropertyName("data_ultima_atualizacao")]
        [JsonInclude]
        public DateTime? DataUltimaAtualizacao { get; set; }
    }
}
