using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class OAuthTokenResponse
    {
        [JsonPropertyName("access_token")] public string AccessToken { get; set; }
        [JsonPropertyName("token_type")] public string TokenType { get; set; } = "bearer";
        [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }
        [JsonPropertyName("refresh_token")] public string RefreshToken { get; set; }
        [JsonPropertyName("scope")] public string Scope { get; set; }
    }
}
