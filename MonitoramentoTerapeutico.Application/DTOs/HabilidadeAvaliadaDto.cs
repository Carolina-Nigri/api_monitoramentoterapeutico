using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class HabilidadeAvaliadaDto
    {
        [JsonPropertyName("sessao_id")]
        public string SessaoId { get; set; }
        
        [JsonPropertyName("habilidade_id")]
        public string HabilidadeId { get; set; }
        
        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }
        
        [JsonPropertyName("categoria_id")]
        public string CategoriaId { get; set; }
        
        [JsonPropertyName("protocolo_id")]
        public string ProtocoloId { get; set; }
        
        [JsonPropertyName("oportunidades")]
        public int Oportunidades { get; set; }
        
        [JsonPropertyName("acertos")]
        public int Acertos { get; set; }
        
        [JsonPropertyName("data_hora")]
        public DateTime DataHora { get; set; }
        
        [JsonPropertyName("nivel_suporte")]
        public List<string> NivelSuporte { get; set; } = new List<string>();
        
        [JsonPropertyName("tipo_reforco")]
        public List<string> TipoReforco { get; set; } = new List<string>();
        
        [JsonPropertyName("comportamento_observado")]
        public string ComportamentoObservado { get; set; }
        
        [JsonPropertyName("generalizacao")]
        public string Generalizacao { get; set; }
        
        [JsonPropertyName("recurso_terapeutico_id")]
        public string RecursoTerapeuticoId { get; set; }
    }
}