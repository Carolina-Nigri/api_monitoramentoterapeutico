using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public record LoginRequest(
        [property: JsonPropertyName("nome_usuario")] string NomeUsuario,
        [property: JsonPropertyName("senha")] string Senha
    );

    public record LoginResponse(
        [property: JsonPropertyName("usuario")] Usuario Usuario,
        [property: JsonPropertyName("token")] string Token
    );
}
