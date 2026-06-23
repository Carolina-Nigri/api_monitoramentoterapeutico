using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class Paciente
    {
        public string Id { get; set; }
        public string TerapeutaId { get; set; }
        public string Nome { get; set; }
        public string DataNascimento { get; set; }
        public string Diagnostico { get; set; }
        public string Observacoes { get; set; }
        public string NomeUsuario { get; set; }
        public string SenhaJogo { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Ativo { get; set; }
        public bool UsarJogosDigitais { get; set; }

        public Paciente()
        {
            Id = Guid.NewGuid().ToString();
            DataCadastro = DateTime.UtcNow;
            Ativo = true;
            UsarJogosDigitais = true;  // Padrão: habilitado
        }
    }
}