using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class MetaTerapeutica
    {
        public string Id { get; set; }
        public string PacienteId { get; set; }
        public string CategoriaId { get; set; }
        public string ProtocoloId { get; set; }
        public string HabilidadeId { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int Objetivo { get; set; }
        public int? Progresso { get; set; }
    }
}
