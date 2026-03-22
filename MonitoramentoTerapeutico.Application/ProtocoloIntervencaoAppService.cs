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
    public class ProtocoloIntervencaoAppService(
        IProtocoloIntervencaoService protocoloService,
        IMapper mapper) : IProtocoloIntervencaoAppService
    {
        private readonly IProtocoloIntervencaoService _protocoloService = protocoloService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> CriarProtocoloAsync(ProtocoloIntervencaoDto protocoloDto)
        {
            var protocolo = _mapper.Map<ProtocoloIntervencao>(protocoloDto);
            protocolo.Id = Guid.NewGuid().ToString();
            protocolo.DataCriacao = DateTime.UtcNow;
            return await _protocoloService.CriarProtocoloAsync(protocolo);
        }

        public async Task<bool> AtualizarProtocoloAsync(ProtocoloIntervencaoDto protocoloDto)
        {
            var protocolo = _mapper.Map<ProtocoloIntervencao>(protocoloDto);
            return await _protocoloService.AtualizarProtocoloAsync(protocolo);
        }

        public async Task<bool> DeletarProtocoloAsync(string id)
        {
            return await _protocoloService.DeletarProtocoloAsync(id);
        }

        public async Task<ProtocoloIntervencaoDto> ObterProtocoloPorIdAsync(string id)
        {
            var protocolo = await _protocoloService.ObterProtocoloPorIdAsync(id);
            return _mapper.Map<ProtocoloIntervencaoDto>(protocolo);
        }

        public async Task<List<ProtocoloIntervencaoDto>> ListarProtocolosAsync()
        {
            var protocolos = await _protocoloService.ListarProtocolosAsync();
            return _mapper.Map<List<ProtocoloIntervencaoDto>>(protocolos);
        }

        public async Task<bool> VerificarNomeJaExisteAsync(string nome, string protocoloIdAIgnorar = null)
        {
            var protocolos = await _protocoloService.ListarProtocolosAsync();
            return protocolos.Any(p =>
                p.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase) &&
                p.Id != protocoloIdAIgnorar);
        }
    }
}
