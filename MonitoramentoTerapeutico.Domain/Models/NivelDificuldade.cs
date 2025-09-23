namespace MonitoramentoTerapeutico.Domain.Models
{
    public class NivelDificuldade
    {
        public string PacienteId { get; set; }
        public string Categoria { get; set; }
        public int Nivel { get; set; }
    }
}