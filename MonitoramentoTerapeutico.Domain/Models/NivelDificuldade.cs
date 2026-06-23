namespace MonitoramentoTerapeutico.Domain.Models
{
    public class NivelDificuldade
    {
        public string PacienteId { get; set; }
        public string CategoriaId { get; set; }
        public string ProtocoloId { get; set; }
        public int Nivel { get; set; }
    }
}