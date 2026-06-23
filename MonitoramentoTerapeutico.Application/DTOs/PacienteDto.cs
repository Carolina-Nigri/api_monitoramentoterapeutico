using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class PacienteDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("terapeuta_id")]
        public string TerapeutaId { get; set; }
        
        [JsonPropertyName("nome")]
        public string Nome { get; set; }
        
        [JsonPropertyName("data_nascimento")]
        public string DataNascimento { get; set; }
        
        [JsonPropertyName("diagnostico")]
        public string Diagnostico { get; set; }
        
        [JsonPropertyName("observacoes")]
        public string Observacoes { get; set; }
        
        [JsonPropertyName("nome_usuario")]
        public string NomeUsuario { get; set; }
        
        [JsonPropertyName("data_cadastro")]
        public DateTime DataCadastro { get; set; }
        
        [JsonPropertyName("usar_jogos_digitais")]
        public bool UsarJogosDigitais { get; set; }
    }
}
