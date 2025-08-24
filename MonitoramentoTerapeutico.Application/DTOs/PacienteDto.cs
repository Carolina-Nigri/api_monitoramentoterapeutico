using System;

namespace MonitoramentoTerapeutico.Application.DTOs
{
    public class PacienteDto
    {
        public string Id { get; set; }
        public string TerapeutaId { get; set; }
        public string Nome { get; set; }
        public string DataNascimento { get; set; }
        public string Diagnostico { get; set; }
        public string Observacoes { get; set; }
        public string NomeUsuario { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }
    }
}
