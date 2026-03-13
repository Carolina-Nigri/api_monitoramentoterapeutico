using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IProtocoloIntervencaoRepository
    {
        Task<bool> CriarProtocoloAsync(ProtocoloIntervencao protocolo);
        Task<bool> AtualizarProtocoloAsync(ProtocoloIntervencao protocolo);
        Task<bool> DeletarProtocoloAsync(string id);
        Task<ProtocoloIntervencao> ObterProtocoloPorIdAsync(string id);
        Task<List<ProtocoloIntervencao>> ListarProtocolosAsync();
    }
}
