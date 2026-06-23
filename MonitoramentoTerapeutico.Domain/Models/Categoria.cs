namespace MonitoramentoTerapeutico.Domain.Models
{
    public class Categoria
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string ProtocoloId { get; set; }  // FK referenciando ProtocoloIntervencao
        public System.DateTime DataCriacao { get; set; }
    }
}
