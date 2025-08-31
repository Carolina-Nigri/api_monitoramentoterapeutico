using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class HabilidadesAppService(IHabilidadesService habilidadesService) : IHabilidadesAppService
    {
        private readonly IHabilidadesService _habilidadesService = habilidadesService;

        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            return await _habilidadesService.BuscarListaHabilidades();
        }

        public async Task<List<string>> ListarCategoriasHabilidades()
        {
            return await _habilidadesService.ListarCategoriasHabilidades();
        }
    }
}
