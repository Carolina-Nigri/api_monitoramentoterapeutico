using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class MetricaDesempenho
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }
        
        [JsonPropertyName("jogo_id")]
        public string JogoId { get; set; }
        
        [JsonPropertyName("categoria_habilidade")]
        public string CategoriaHabilidade { get; set; }
        
        [JsonPropertyName("quantidade_acertos")]
        public int QuantidadeAcertos { get; set; }
        
        [JsonPropertyName("quantidade_oportunidades")]
        public int QuantidadeOportunidades { get; set; }
        
        [JsonPropertyName("data_registro")]
        public DateTime DataRegistro { get; set; }
        
        [JsonPropertyName("duracao_sessao")]
        public int DuracaoSessao { get; set; } // em segundos
        
        [JsonPropertyName("nivel_dificuldade")]
        public int NivelDificuldade { get; set; }
    }
}