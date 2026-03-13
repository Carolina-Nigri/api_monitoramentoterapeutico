using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface ICategoriaRepository
    {
        Task<bool> CriarCategoriaAsync(Categoria categoria);
        Task<bool> AtualizarCategoriaAsync(Categoria categoria);
        Task<bool> DeletarCategoriaAsync(string id);
        Task<Categoria> ObterCategoriaPorIdAsync(string id);
        Task<List<Categoria>> ListarCategoriasAsync();
        Task<List<Categoria>> ListarCategoriasPorProtocoloAsync(string protocoloId);
    }
}
