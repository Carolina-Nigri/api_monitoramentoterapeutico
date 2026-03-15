using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class HabilidadeDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        [JsonPropertyName("descricao")]
        public string Descricao { get; set; }

        [JsonPropertyName("categoria_id")]
        public string CategoriaId { get; set; }

        [JsonPropertyName("protocolo_id")]
        public string ProtocoloId { get; set; }

        [JsonPropertyName("nivel")]
        public int Nivel { get; set; }
    }
}