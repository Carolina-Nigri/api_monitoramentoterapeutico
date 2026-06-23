using MonitoramentoTerapeutico.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface ICategoriaAppService
    {
        Task<bool> CriarCategoriaAsync(CategoriaDto categoria);
        Task<bool> AtualizarCategoriaAsync(CategoriaDto categoria);
        Task<bool> DeletarCategoriaAsync(string id);
        Task<CategoriaDto> ObterCategoriaPorIdAsync(string id);
        Task<List<CategoriaDto>> ListarCategoriasAsync();
        Task<List<CategoriaDto>> ListarCategoriasPorProtocoloAsync(string protocoloId);
        Task<bool> VerificarNomeJaExisteNoProtocoloAsync(string nome, string protocoloId, string categoriaIdAIgnorar = null);
    }
}
