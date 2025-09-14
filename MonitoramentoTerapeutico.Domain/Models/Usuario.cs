using System;
using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class Usuario
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("criador_id")]
        public string CriadorId { get; set; }

        [JsonPropertyName("responsavel_id")]
        public string TerapeutaResponsavelId { get; set; }

        [JsonPropertyName("organizacao_id")]
        public string OrganizacaoId { get; set; }

        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        [JsonPropertyName("nome_usuario")]
        public string NomeUsuario { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("telefone")]
        public string Telefone { get; set; }

        [JsonPropertyName("senha")]
        public string Senha { get; set; }

        [JsonPropertyName("tipo")]
        public string Tipo { get; set; }

        [JsonPropertyName("data_criacao")]
        public DateTime DataCriacao { get; set; }

        [JsonPropertyName("ativo")]
        public bool Ativo { get; set; }
    }
}
