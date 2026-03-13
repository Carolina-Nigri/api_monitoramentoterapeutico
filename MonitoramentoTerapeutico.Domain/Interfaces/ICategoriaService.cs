using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface ICategoriaService
    {
        Task<bool> CriarCategoriaAsync(Categoria categoria);
        Task<bool> AtualizarCategoriaAsync(Categoria categoria);
        Task<bool> DeletarCategoriaAsync(string id);
        Task<Categoria> ObterCategoriaPorIdAsync(string id);
        Task<List<Categoria>> ListarCategoriasAsync();
        Task<List<Categoria>> ListarCategoriasPorProtocoloAsync(string protocoloId);
        Task<bool> ValidarCategoriaAsync(Categoria categoria);
    }
}
