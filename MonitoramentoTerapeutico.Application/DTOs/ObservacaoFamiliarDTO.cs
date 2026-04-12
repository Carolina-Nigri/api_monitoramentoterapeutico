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

        [JsonPropertyName("alimentacao_apetite")]
        [JsonInclude]
        public int? AlimentacaoApetite { get; set; }

        [JsonPropertyName("sensibilidade_estimulos")]
        [JsonInclude]
        public int? SensibilidadeEstimulos { get; set; }

        [JsonPropertyName("adaptacao_mudancas")]
        [JsonInclude]
        public int? AdaptacaoMudancas { get; set; }

        [JsonPropertyName("observacao_narrativa")]
        [JsonInclude]
        public string ObservacaoNarrativa { get; set; }

        [JsonPropertyName("data_ultima_atualizacao")]
        [JsonInclude]
        public DateTime? DataUltimaAtualizacao { get; set; }
    }
}
