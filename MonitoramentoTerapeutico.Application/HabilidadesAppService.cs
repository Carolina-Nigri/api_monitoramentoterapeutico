using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class HabilidadesAppService(IHabilidadesService habilidadesService, IMapper mapper) : IHabilidadesAppService
    {
        private readonly IHabilidadesService _habilidadesService = habilidadesService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> CriarHabilidadeAsync(HabilidadeDto habilidadeDto)
        {
            var habilidade = _mapper.Map<Habilidade>(habilidadeDto);
            habilidade.Id = Guid.NewGuid().ToString();
            return await _habilidadesService.CriarHabilidadeAsync(habilidade);
        }

        public async Task<bool> AtualizarHabilidadeAsync(HabilidadeDto habilidadeDto)
        {
            var habilidade = _mapper.Map<Habilidade>(habilidadeDto);
            return await _habilidadesService.AtualizarHabilidadeAsync(habilidade);
        }

        public async Task<bool> DeletarHabilidadeAsync(string id, string protocoloId)
        {
            return await _habilidadesService.DeletarHabilidadeAsync(id, protocoloId);
        }

        public async Task<HabilidadeDto> ObterHabilidadePorIdAsync(string id, string protocoloId)
        {
            var habilidade = await _habilidadesService.ObterHabilidadePorIdAsync(id, protocoloId);
            return habilidade != null ? _mapper.Map<HabilidadeDto>(habilidade) : null;
        }

        public async Task<List<HabilidadeDto>> ListarHabilidadesPorProtocoloAsync(string protocoloId)
        {
            var habilidades = await _habilidadesService.ListarHabilidadesPorProtocoloAsync(protocoloId);
            return _mapper.Map<List<HabilidadeDto>>(habilidades);
        }

        public async Task<List<HabilidadeDto>> ListarHabilidadesPorCategoriaAsync(string categoriaId, string protocoloId)
        {
            var habilidades = await _habilidadesService.ListarHabilidadesPorCategoriaAsync(categoriaId, protocoloId);
            return _mapper.Map<List<HabilidadeDto>>(habilidades);
        }
        
        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            return await _habilidadesService.BuscarListaHabilidades();
        }

        public async Task<bool> VerificarNomeJaExisteNaCategoriaAsync(string nome, string categoriaId, string protocoloId, string habilidadeIdAIgnorar = null)
        {
            var habilidades = await _habilidadesService.ListarHabilidadesPorCategoriaAsync(categoriaId, protocoloId);
            return habilidades.Any(h =>
                h.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase) &&
                h.Id != habilidadeIdAIgnorar);
        }
    }
}
