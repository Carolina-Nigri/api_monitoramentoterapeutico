using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class TokenRequestForm
    {
        [JsonPropertyName("grant_type"), FromForm(Name = "grant_type")] 
        public string GrantType { get; set; }
        
        [JsonPropertyName("client_id"), FromForm(Name = "client_id")] 
        public string ClientId { get; set; } // Para grant_type=client_credentials

        [JsonPropertyName("client_secret"), FromForm(Name = "client_secret")] 
        public string ClientSecret { get; set; } // Para grant_type=client_credentials
        
        [JsonPropertyName("username"), FromForm(Name = "username")] 
        public string Username { get; set; } // Para grant_type=password
        
        [JsonPropertyName("password"), FromForm(Name = "password")] 
        public string Password { get; set; } // Para grant_type=password
    }
}
