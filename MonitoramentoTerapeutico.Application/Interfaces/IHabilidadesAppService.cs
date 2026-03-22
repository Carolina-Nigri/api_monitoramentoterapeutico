using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IHabilidadesAppService
    {
        Task<bool> CriarHabilidadeAsync(HabilidadeDto habilidadeDto);
        Task<bool> AtualizarHabilidadeAsync(HabilidadeDto habilidadeDto);
        Task<bool> DeletarHabilidadeAsync(string id, string protocoloId);
        Task<HabilidadeDto> ObterHabilidadePorIdAsync(string id, string protocoloId);
        Task<List<HabilidadeDto>> ListarHabilidadesPorProtocoloAsync(string protocoloId);
        Task<List<HabilidadeDto>> ListarHabilidadesPorCategoriaAsync(string categoriaId, string protocoloId);
        Task<List<Habilidade>> BuscarListaHabilidades();
        Task<bool> VerificarNomeJaExisteNaCategoriaAsync(string nome, string categoriaId, string protocoloId, string habilidadeIdAIgnorar = null);
    }
}
