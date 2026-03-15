using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IHabilidadesRepository
    {
        #region Habilidade
        Task<bool> CriarHabilidadeAsync(Habilidade habilidade);
        Task<bool> AtualizarHabilidadeAsync(Habilidade habilidade);
        Task<bool> DeletarHabilidadeAsync(string id, string protocoloId);
        Task<Habilidade> ObterHabilidadePorIdAsync(string id, string protocoloId);
        Task<List<Habilidade>> ListarHabilidadesPorProtocoloAsync(string protocoloId);
        Task<List<Habilidade>> ListarHabilidadesPorCategoriaAsync(string categoriaId, string protocoloId);
        Task<List<Habilidade>> BuscarListaHabilidades();
        #endregion

        #region HabilidadeAvaliada
        Task SalvarListaHabilidadesAvaliadas(List<HabilidadeAvaliada> listaHabilidades);
        Task<bool> DeletarTodasHabilidadesAvaliadasPorPacienteAsync(string pacienteId);
        Task<List<HabilidadeAvaliada>> BuscarHabilidadesAvaliadasPorPacienteAsync(string pacienteId);
        Task<List<HabilidadeAvaliada>> BuscarHabilidadesAvaliadasPorSessaoAsync(string sessaoId);
        #endregion
   }
}
