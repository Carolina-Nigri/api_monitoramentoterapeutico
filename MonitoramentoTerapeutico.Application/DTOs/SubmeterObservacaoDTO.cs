using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class SubmeterObservacaoDTO
    {
        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }

        [JsonPropertyName("data_observacao")]
        public DateTime? DataObservacao { get; set; }

        [JsonPropertyName("qualidade_sono")]
        public int? QualidadeSono { get; set; }

        [JsonPropertyName("humor")]
        public int? Humor { get; set; }

        [JsonPropertyName("disposicao")]
        public int? Disposicao { get; set; }

        [JsonPropertyName("agressividade")]
        public int? Agressividade { get; set; }

        [JsonPropertyName("sociabilidade")]
        public int? Sociabilidade { get; set; }

        [JsonPropertyName("alimentacao_apetite")]
        public int? AlimentacaoApetite { get; set; }

        [JsonPropertyName("sensibilidade_estimulos")]
        public int? SensibilidadeEstimulos { get; set; }

        [JsonPropertyName("adaptacao_mudancas")]
        public int? AdaptacaoMudancas { get; set; }

        [JsonPropertyName("observacao_narrativa")]
        public string ObservacaoNarrativa { get; set; }
    }
}
