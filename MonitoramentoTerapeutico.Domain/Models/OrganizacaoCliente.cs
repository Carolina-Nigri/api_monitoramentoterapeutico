using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class OrganizacaoCliente
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nome { get; set; } = string.Empty;

        public string ClientId { get; set; } = string.Empty;  // público
        public string ClientSecret { get; set; } = string.Empty; // hash seguro

        public string AdministradorPrincipalId { get; set; } = string.Empty; // FK para Usuario administrador
        public bool Ativo { get; set; } = true;

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}
