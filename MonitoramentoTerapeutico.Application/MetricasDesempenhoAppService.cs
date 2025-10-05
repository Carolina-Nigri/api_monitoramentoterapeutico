using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class MetricasDesempenhoAppService(IMetricasDesempenhoService service, IMapper mapper) : IMetricasDesempenhoAppService
    {
        private readonly IMetricasDesempenhoService _service = service;
        private readonly IMapper _mapper = mapper;

        public async Task<string> CriarMetricaDesempenho(MetricaDesempenhoDto metricaDto)
        {
            var metrica = _mapper.Map<MetricaDesempenho>(metricaDto);
            metrica.Id = System.Guid.NewGuid().ToString();
            return await _service.CriarMetricaDesempenho(metrica);
        }

        public async Task<List<MetricaDesempenhoDto>> ListarMetricasDesempenhoPorPaciente(string pacienteId)
        {
            var metricas = await _service.ListarMetricasDesempenhoPorPaciente(pacienteId);
            return _mapper.Map<List<MetricaDesempenhoDto>>(metricas);
        }
    }
}