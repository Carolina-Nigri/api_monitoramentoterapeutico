using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class CategoriaDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        [JsonPropertyName("protocolo_id")]
        public string ProtocoloId { get; set; }

        [JsonPropertyName("data_criacao")]
        public DateTime DataCriacao { get; set; }
    }
}
