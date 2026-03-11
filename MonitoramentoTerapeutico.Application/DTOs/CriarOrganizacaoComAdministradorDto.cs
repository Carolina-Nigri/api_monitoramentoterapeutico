using System.Text.Json.Serialization;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class CriarOrganizacaoComAdministradorDto
    {
        [JsonPropertyName("nomeOrganizacao")]
        public string NomeOrganizacao { get; set; }

        [JsonPropertyName("clientId")]
        public string ClientId { get; set; }

        [JsonPropertyName("cpfAdministrador")]
        public string CpfAdministrador { get; set; }

        [JsonPropertyName("nomeAdministrador")]
        public string NomeAdministrador { get; set; }

        [JsonPropertyName("nomeUsuarioAdministrador")]
        public string NomeUsuarioAdministrador { get; set; }

        [JsonPropertyName("emailAdministrador")]
        public string EmailAdministrador { get; set; }

        [JsonPropertyName("senhaAdministrador")]
        public string SenhaAdministrador { get; set; }

        [JsonPropertyName("telefoneAdministrador")]
        public string TelefoneAdministrador { get; set; }
    }
}