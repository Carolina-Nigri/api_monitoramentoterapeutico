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
    public class SessaoInterativaAppService(
        ISessaoInterativaService sessaoInterativaService,
        IMapper mapper) : ISessaoInterativaAppService
    {
        private readonly ISessaoInterativaService _sessaoInterativaService = sessaoInterativaService;
        private readonly IMapper _mapper = mapper;

        public async Task SalvarSessaoInterativa(SessaoInterativaDto sessao)
         {
            await _sessaoInterativaService.SalvarSessaoInterativa(_mapper.Map<SessaoInterativa>(sessao));
         }

         public async Task<List<SessaoInterativaDto>> BuscarSessoesInterativasPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null)
         {
            var sessoes = await _sessaoInterativaService.BuscarSessoesInterativasPorPacienteAsync(pacienteId, dataInicio, dataFim);
            
            return sessoes.Select(sessao => _mapper.Map<SessaoInterativaDto>(sessao)).ToList();
         }

         public async Task<List<SessaoInterativaDto>> BuscarSessoesInterativasPorUsuario(string usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null)
         {
            var sessoes = await _sessaoInterativaService.BuscarSessoesInterativasPorUsuarioAsync(usuarioId, dataInicio, dataFim);
            
            return sessoes.Select(sessao => _mapper.Map<SessaoInterativaDto>(sessao)).ToList();
         }
    }
}
