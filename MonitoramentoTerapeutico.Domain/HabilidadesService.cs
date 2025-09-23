using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class HabilidadesService(IHabilidadesRepository habilidadesRepository) : IHabilidadesService
    {
        private readonly IHabilidadesRepository _habilidadesRepository = habilidadesRepository;

        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            return await _habilidadesRepository.BuscarListaHabilidades();
        }

        public async Task<List<string>> ListarCategoriasHabilidades()
        {
            return await _habilidadesRepository.BuscarListaCategoriasHabilidadesAsync();
        }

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
    }
}
