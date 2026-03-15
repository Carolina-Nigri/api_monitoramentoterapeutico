using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class MetricaDesempenhoDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }

        [JsonPropertyName("jogo_id")]
        public string JogoId { get; set; }

        [JsonPropertyName("categoria_id")]
        public string CategoriaId { get; set; }

        [JsonPropertyName("protocolo_id")]
        public string ProtocoloId { get; set; }

        [JsonPropertyName("acertos")]
        public int Acertos { get; set; }

        [JsonPropertyName("oportunidades")]
        public int Oportunidades { get; set; }

        [JsonPropertyName("data_registro")]
        public DateTime DataRegistro { get; set; }

        [JsonPropertyName("duracao_sessao")]
        public int DuracaoSessao { get; set; }

        [JsonPropertyName("nivel_dificuldade")]
        public int NivelDificuldade { get; set; }
    }
}