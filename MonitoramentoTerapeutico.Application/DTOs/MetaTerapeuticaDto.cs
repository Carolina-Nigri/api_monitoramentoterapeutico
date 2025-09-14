using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class MetaTerapeuticaDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("pacienteId")]
        public string PacienteId { get; set; }

        [JsonPropertyName("categoria")]
        public string Categoria { get; set; }

        [JsonPropertyName("habilidadeId")]
        public string HabilidadeId { get; set; }

        [JsonPropertyName("descricao")]
        public string Descricao { get; set; }

        [JsonPropertyName("dataInicio")]
        public DateTime DataInicio { get; set; }

        [JsonPropertyName("dataConclusao")]
        public DateTime? DataConclusao { get; set; }

        [JsonPropertyName("objetivo")]
        public int Objetivo { get; set; }

        [JsonPropertyName("progresso")]
        public int? Progresso { get; set; }
    }
}