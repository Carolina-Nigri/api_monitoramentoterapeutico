namespace MonitoramentoTerapeutico.Domain.Models
{
    public class Habilidade
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string CategoriaId { get; set; }
        public string ProtocoloId { get; set; }
        public int Nivel { get; set; }
    }
}
