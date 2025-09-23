using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class SessaoInterativaService(
        ISessaoInterativaRepository sessaoRepository,
        IHabilidadesService habilidadesService) : ISessaoInterativaService
    {
        private readonly ISessaoInterativaRepository _sessaoRepository = sessaoRepository;
        private readonly IHabilidadesService _habilidadesSevice = habilidadesService;

        public async Task SalvarSessaoInterativa(SessaoInterativa sessao)
        {
            var novaSessaoId = Guid.NewGuid().ToString();
            sessao.Id = novaSessaoId;
            await _sessaoRepository.SalvarSessaoInterativa(sessao);

            sessao.Habilidades.ForEach(habilidade =>
            {
                habilidade.SessaoId = novaSessaoId;
                habilidade.PacienteId = sessao.PacienteId;
                habilidade.DataHora = sessao.DataHora;
            });
            await _habilidadesSevice.SalvarListaHabilidadesAvaliadas(sessao.Habilidades);
        }

        public async Task<bool> DeletarTodasSessoesInterativasPorPacienteAsync(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return false;

             return await _sessaoRepository.DeletarTodasSessoesInterativasPorPacienteAsync(pacienteId);
        }

        public async Task<List<SessaoInterativa>> BuscarSessoesInterativasPorPacienteAsync(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return new List<SessaoInterativa>();

            var sessoes = await _sessaoRepository.BuscarSessoesInterativasPorPacienteAsync(pacienteId, dataInicio, dataFim);
            
            foreach (var sessao in sessoes)
            {
                var habilidades = await _habilidadesSevice.BuscarHabilidadesAvaliadasPorSessaoAsync(sessao.Id);
                sessao.Habilidades = habilidades ?? new List<HabilidadeAvaliada>();
            }

            return sessoes;
        }

        public async Task<List<SessaoInterativa>> BuscarSessoesInterativasPorUsuarioAsync(string usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            if (string.IsNullOrWhiteSpace(usuarioId))
                return new List<SessaoInterativa>();

            var sessoes = await _sessaoRepository.BuscarSessoesInterativasPorUsuarioAsync(usuarioId, dataInicio, dataFim);
            
            foreach (var sessao in sessoes)
            {
                var habilidades = await _habilidadesSevice.BuscarHabilidadesAvaliadasPorSessaoAsync(sessao.Id);
                sessao.Habilidades = habilidades ?? new List<HabilidadeAvaliada>();
            }

            return sessoes;
        }
    }
}
