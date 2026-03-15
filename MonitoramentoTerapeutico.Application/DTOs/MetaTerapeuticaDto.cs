using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class MetaTerapeuticaDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }

        [JsonPropertyName("categoria_id")]
        public string CategoriaId { get; set; }

        [JsonPropertyName("protocolo_id")]
        public string ProtocoloId { get; set; }

        [JsonPropertyName("habilidade_id")]
        public string HabilidadeId { get; set; }

        [JsonPropertyName("descricao")]
        public string Descricao { get; set; }

        [JsonPropertyName("data_inicio")]
        public DateTime DataInicio { get; set; }

        [JsonPropertyName("data_conclusao")]
        public DateTime? DataConclusao { get; set; }

        [JsonPropertyName("objetivo")]
        public int Objetivo { get; set; }

        [JsonPropertyName("progresso")]
        public int? Progresso { get; set; }
    }
}