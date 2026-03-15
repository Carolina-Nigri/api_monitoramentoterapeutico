using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class NivelDificuldadeDto
    {
        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }

        [JsonPropertyName("categoria_id")]
        public string CategoriaId { get; set; }

        [JsonPropertyName("protocolo_id")]
        public string ProtocoloId { get; set; }

        [JsonPropertyName("nivel")]
        public int Nivel { get; set; }
    }
}