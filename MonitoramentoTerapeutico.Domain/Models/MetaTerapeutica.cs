using System;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class MetaTerapeutica
    {
        public string Id { get; set; } // partitionkey
        public string PacienteId { get; set; } // rowkey
        public string Categoria { get; set; }
        public string HabilidadeId { get; set; }
        public string Descricao { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int Objetivo { get; set; }
        public int? Progresso { get; set; }
    }
}
