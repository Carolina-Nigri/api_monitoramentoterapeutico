using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class ObservacaoFamiliarService(
        IObservacaoFamiliarRepository observacaoRepository) : IObservacaoFamiliarService
    {
        private readonly IObservacaoFamiliarRepository _observacaoRepository = observacaoRepository;

        public async Task<string> SalvarObservacao(ObservacaoFamiliar obs)
        {
            if (obs == null)
                throw new ArgumentNullException(nameof(obs));

            if (string.IsNullOrWhiteSpace(obs.PacienteId))
                throw new ArgumentException("PacienteId é obrigatório");

            if (string.IsNullOrWhiteSpace(obs.CuidadorId))
                throw new ArgumentException("CuidadorId é obrigatório");

            return await _observacaoRepository.SalvarObservacao(obs);
        }

        public async Task<bool> AtualizarObservacao(ObservacaoFamiliar obs)
        {
            if (obs == null)
                throw new ArgumentNullException(nameof(obs));

            if (string.IsNullOrWhiteSpace(obs.Id))
                throw new ArgumentException("Id é obrigatório para atualizar");

            return await _observacaoRepository.AtualizarObservacao(obs);
        }

        public async Task<ObservacaoFamiliar> BuscarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id é obrigatório");

            return await _observacaoRepository.BuscarPorId(id);
        }

        public async Task<List<ObservacaoFamiliar>> BuscarPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                throw new ArgumentException("PacienteId é obrigatório");

            return await _observacaoRepository.BuscarPorPaciente(pacienteId, dataInicio, dataFim);
        }

        public async Task<ObservacaoFamiliar> BuscarPorPacienteEData(string pacienteId, DateTime data)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                throw new ArgumentException("PacienteId é obrigatório");

            return await _observacaoRepository.BuscarPorPacienteEData(pacienteId, data);
        }

        public async Task<bool> DeletarObservacao(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id é obrigatório");

            return await _observacaoRepository.DeletarObservacao(id);
        }
    }
}
