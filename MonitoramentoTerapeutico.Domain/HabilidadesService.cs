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
    }
}
