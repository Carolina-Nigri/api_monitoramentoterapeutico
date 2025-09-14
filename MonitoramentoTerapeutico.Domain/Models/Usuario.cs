using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class Usuario
    {
        public string Id { get; set; }
        public string CriadorId { get; set; }
        public string TerapeutaResponsavelId { get; set; }
        public string OrganizacaoId { get; set; }
        public string Nome { get; set; }
        public string NomeUsuario { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Senha { get; set; }
        public string Tipo { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool Ativo { get; set; }
    }
}
