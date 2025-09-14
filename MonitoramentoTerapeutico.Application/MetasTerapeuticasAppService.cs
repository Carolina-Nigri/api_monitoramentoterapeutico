using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class MetasTerapeuticasAppService(
        IMetasTerapeuticasService metasTerapeuticasService,
        IMapper mapper) : IMetasTerapeuticasAppService
    {
        private readonly IMetasTerapeuticasService _metasTerapeuticasService = metasTerapeuticasService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeuticaDto metaDto)
        {
            var meta = _mapper.Map<MetaTerapeutica>(metaDto);
            meta.Id = Guid.NewGuid().ToString();
            return await _metasTerapeuticasService.CriarMetaTerapeuticaAsync(meta);
        }

        public async Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeuticaDto metaDto)
        {
            var meta = _mapper.Map<MetaTerapeutica>(metaDto);
            return await _metasTerapeuticasService.AtualizarMetaTerapeuticaAsync(meta);
        }

        public async Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId)
        {
            return await _metasTerapeuticasService.DeletarMetaTerapeuticaAsync(id, pacienteId);
        }

        public async Task<List<MetaTerapeuticaDto>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId)
        {
            var metas = await _metasTerapeuticasService.ListarMetasTerapeuticasPorPacienteAsync(pacienteId);
            return _mapper.Map<List<MetaTerapeuticaDto>>(metas);
        }
    }
}