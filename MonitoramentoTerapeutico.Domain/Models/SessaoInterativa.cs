using System;
using System.Collections.Generic;

namespace MonitoramentoTerapeutico.Domain.Models
{
    public class SessaoInterativa
    {
        public string Id { get; set; }
        public string PacienteId { get; set; }
        public string UsuarioId { get; set; }
        public List<string> ProtocoloIds { get; set; } = new List<string>();
        public List<HabilidadeAvaliada> Habilidades { get; set; }
        public DateTime DataHora { get; set; }
    }
}