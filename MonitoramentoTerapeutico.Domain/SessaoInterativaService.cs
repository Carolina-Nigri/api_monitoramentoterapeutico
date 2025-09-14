using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class SessaoInterativaService(
        ISessaoInterativaRepository sessaoRepository,
        IHabilidadesRepository habilidadesRepository) : ISessaoInterativaService
    {
        private readonly ISessaoInterativaRepository _sessaoRepository = sessaoRepository;
        private readonly IHabilidadesRepository _habilidadesRepository = habilidadesRepository;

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
            await _habilidadesRepository.SalvarListaHabilidadesAvaliadas(sessao.Habilidades);
        }

        public async Task<bool> DeletarTodasSessoesInterativasPorPacienteAsync(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return false;

             return await _sessaoRepository.DeletarTodasSessoesInterativasPorPacienteAsync(pacienteId);
        }
    }
}
