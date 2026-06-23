using MonitoramentoTerapeutico.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IProtocoloIntervencaoAppService
    {
        Task<bool> CriarProtocoloAsync(ProtocoloIntervencaoDto protocolo);
        Task<bool> AtualizarProtocoloAsync(ProtocoloIntervencaoDto protocolo);
        Task<bool> DeletarProtocoloAsync(string id);
        Task<ProtocoloIntervencaoDto> ObterProtocoloPorIdAsync(string id);
        Task<List<ProtocoloIntervencaoDto>> ListarProtocolosAsync();
        Task<bool> VerificarNomeJaExisteAsync(string nome, string protocoloIdAIgnorar = null);
    }
}
