using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class HabilidadesService(IHabilidadesRepository habilidadesRepository) : IHabilidadesService
    {
        private readonly IHabilidadesRepository _habilidadesRepository = habilidadesRepository;

        #region Habilidade
        public async Task<bool> CriarHabilidadeAsync(Habilidade habilidade)
        {
            if (!await ValidarHabilidadeAsync(habilidade))
                return false;

            return await _habilidadesRepository.CriarHabilidadeAsync(habilidade);
        }

        public async Task<bool> AtualizarHabilidadeAsync(Habilidade habilidade)
        {
            if (string.IsNullOrWhiteSpace(habilidade?.Id))
                return false;

            if (!await ValidarHabilidadeAsync(habilidade))
                return false;

            var habilidadeExistente = await _habilidadesRepository.ObterHabilidadePorIdAsync(habilidade.Id, habilidade.ProtocoloId);
            if (habilidadeExistente == null)
                return false;

            return await _habilidadesRepository.AtualizarHabilidadeAsync(habilidade);
        }

        public async Task<bool> DeletarHabilidadeAsync(string id, string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(protocoloId))
                return false;

            return await _habilidadesRepository.DeletarHabilidadeAsync(id, protocoloId);
        }

        public async Task<Habilidade> ObterHabilidadePorIdAsync(string id, string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(protocoloId))
                return null;

            return await _habilidadesRepository.ObterHabilidadePorIdAsync(id, protocoloId);
        }

        public async Task<List<Habilidade>> ListarHabilidadesPorProtocoloAsync(string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(protocoloId))
                return new List<Habilidade>();

            return await _habilidadesRepository.ListarHabilidadesPorProtocoloAsync(protocoloId);
        }

        public async Task<List<Habilidade>> ListarHabilidadesPorCategoriaAsync(string categoriaId, string protocoloId)
        {
            if (string.IsNullOrWhiteSpace(categoriaId) || string.IsNullOrWhiteSpace(protocoloId))
                return new List<Habilidade>();

            return await _habilidadesRepository.ListarHabilidadesPorCategoriaAsync(categoriaId, protocoloId);
        }

        private async Task<bool> ValidarHabilidadeAsync(Habilidade habilidade)
        {
            if (habilidade == null)
                return false;

            if (string.IsNullOrWhiteSpace(habilidade.Nome))
                return false;

            if (string.IsNullOrWhiteSpace(habilidade.CategoriaId))
                return false;

            if (string.IsNullOrWhiteSpace(habilidade.ProtocoloId))
                return false;

            var habilidadesExistentes = await _habilidadesRepository.ListarHabilidadesPorCategoriaAsync(habilidade.CategoriaId, habilidade.ProtocoloId);
            if (habilidadesExistentes != null && habilidadesExistentes.Count > 0)
            {
                var nomeJaExiste = habilidadesExistentes.Any(h => 
                    h.Nome.Equals(habilidade.Nome, System.StringComparison.OrdinalIgnoreCase) &&
                    h.Id != habilidade.Id);
                
                if (nomeJaExiste)
                    return false;
            }

            return await Task.FromResult(true);
        }

        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            return await _habilidadesRepository.BuscarListaHabilidades();
        }
        #endregion

        #region HabilidadeAvaliada
        public async Task<bool> DeletarTodasHabilidadesAvaliadasPorPacienteAsync(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return false;

             return await _habilidadesRepository.DeletarTodasHabilidadesAvaliadasPorPacienteAsync(pacienteId);
        }

        public async Task SalvarListaHabilidadesAvaliadas(List<HabilidadeAvaliada> listaHabilidades)
        {
            await _habilidadesRepository.SalvarListaHabilidadesAvaliadas(listaHabilidades);
        }

        public async Task<List<HabilidadeAvaliada>> BuscarHabilidadesAvaliadasPorPacienteAsync(string pacienteId)
        {
            return await _habilidadesRepository.BuscarHabilidadesAvaliadasPorPacienteAsync(pacienteId);
        }

        public async Task<List<HabilidadeAvaliada>> BuscarHabilidadesAvaliadasPorSessaoAsync(string sessaoId)
        {
            return await _habilidadesRepository.BuscarHabilidadesAvaliadasPorSessaoAsync(sessaoId);
        }
        #endregion
    }
}
