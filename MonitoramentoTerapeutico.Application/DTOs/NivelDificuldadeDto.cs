using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class NivelDificuldadeDto
    {
        [JsonPropertyName("pacienteId")]
        public string PacienteId { get; set; }

        [JsonPropertyName("categoria")]
        public string Categoria { get; set; }

        [JsonPropertyName("nivel")]
        public int Nivel { get; set; }
    }
}