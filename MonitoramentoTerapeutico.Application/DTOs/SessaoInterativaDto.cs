using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class SessaoInterativaDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("paciente_id")]
        public string PacienteId { get; set; }
        
        [JsonPropertyName("usuario_id")]
        public string UsuarioId { get; set; }
        
        [JsonPropertyName("protocolo_ids")]
        public List<string> ProtocoloIds { get; set; } = new List<string>();
        
        [JsonPropertyName("data_hora")]
        public DateTime DataHora { get; set; }
        
        [JsonPropertyName("habilidades")]
        public List<HabilidadeAvaliadaDto> Habilidades { get; set; }
        
        public SessaoInterativaDto()
        {
            Habilidades = new List<HabilidadeAvaliadaDto>();
        }
    }
}