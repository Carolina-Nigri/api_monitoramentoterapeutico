using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class PacientesService(IPacientesRepository pacientesRepository) : IPacientesService
    {
        private readonly IPacientesRepository _pacientesRepository = pacientesRepository;

        public async Task<bool> AtualizarPaciente(Paciente paciente)
        {
            return await _pacientesRepository.AtualizarPacienteAsync(paciente);
        }

        public async Task<bool> CriarPaciente(Paciente paciente)
        {
            return await _pacientesRepository.CriarPacienteAsync(paciente);
        }

        public async Task<bool> DeletarPaciente(string pacienteId, string terapeutaId)
        {
            return await _pacientesRepository.DeletarPacienteAsync(pacienteId, terapeutaId);
        }

        public async Task<List<Paciente>> ListarPacientes(string idUsuario, bool ehCuidador)
        {
            if(!ehCuidador) return await _pacientesRepository.ListarPacientesPorIdTerapeuta(idUsuario);
            
            var idsPacientes = await _pacientesRepository.ObterIdsPacientePorIdCuidador(idUsuario);
            return await _pacientesRepository.BuscarListaPacientesPorListaDeIds(idsPacientes);
        }

        public async Task<Paciente> ObterPacientePorId(string pacienteId, string terapeutaId)
        {
            return await _pacientesRepository.ObterPacientePorId(pacienteId, terapeutaId);
        }

        public async Task<bool> ValidarNomeUsuario(string nomeUsuario)
        {
            return await _pacientesRepository.ValidarNomeUsuarioAsync(nomeUsuario);
        }
    }
}
