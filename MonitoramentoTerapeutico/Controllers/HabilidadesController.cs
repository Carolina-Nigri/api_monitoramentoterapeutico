using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Net.Mime;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/habilidades")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class HabilidadesController(IHabilidadesAppService habilidadesAppService)
    {
        private readonly IHabilidadesAppService _habilidadesAppService = habilidadesAppService;

        [Authorize]
        [HttpGet("lista")]
        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            return await _habilidadesAppService.BuscarListaHabilidades();
        }

        [Authorize]
        [HttpGet("categorias")]
        public async Task<List<string>> ListarCategoriasHabilidades()
        {
            return await _habilidadesAppService.ListarCategoriasHabilidades();
        }
    }
}
