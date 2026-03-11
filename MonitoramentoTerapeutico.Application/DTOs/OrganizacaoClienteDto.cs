using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class OrganizacaoClienteDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        
        [JsonPropertyName("nome")]
        public string Nome { get; set; } = string.Empty;
        
        [JsonPropertyName("clientId")]
        public string ClientId { get; set; } = string.Empty;
        
        [JsonPropertyName("administradorPrincipalId")]
        public string AdministradorPrincipalId { get; set; } = string.Empty;
        
        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
        
        [JsonPropertyName("dataCriacao")]
        public DateTime DataCriacao { get; set; }
    }
}