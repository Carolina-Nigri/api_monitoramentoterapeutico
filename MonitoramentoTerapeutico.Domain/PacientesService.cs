using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class PacientesService(
        IPacientesRepository pacientesRepository,
        IUsuariosRepository usuariosRepository) : IPacientesService
    {
        private readonly IPacientesRepository _pacientesRepository = pacientesRepository;
        private readonly IUsuariosRepository _usuariosRepository = usuariosRepository;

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

        public async Task<List<Usuario>> ObterCuidadoresPorIdPaciente(string pacienteId)
        {
            var idsCuidadores = await _pacientesRepository.ObterIdsCuidadoresPorIdPaciente(pacienteId);
            if (idsCuidadores == null || idsCuidadores.Count == 0)
            {
                return null;
            }
            
            return await _usuariosRepository.BuscarUsuariosPorListaDeIds(idsCuidadores);
        }

        public async Task<bool> AdicionarCuidadorAPaciente(string cuidadorId, string pacienteId)
        {
            return await _pacientesRepository.AdicionarCuidadorAPacienteAsync(cuidadorId, pacienteId);
        }

        public async Task<bool> RemoverCuidadorDePaciente(string cuidadorId, string pacienteId)
        {
            return await _pacientesRepository.RemoverCuidadorDePacienteAsync(cuidadorId, pacienteId);
        }

        public async Task<List<NivelDificuldade>> ObterNiveisDificuldadePorPaciente(string pacienteId)
        {
            return await _pacientesRepository.ObterNiveisDificuldadePorPacienteAsync(pacienteId);
        }

        public async Task<NivelDificuldade> CriarOuAtualizarNivelDificuldade(NivelDificuldade nivelDificuldade)
        {
            return await _pacientesRepository.CriarOuAtualizarNivelDificuldadeAsync(nivelDificuldade);
        }

        public async Task<bool> DeletarNivelDificuldade(string pacienteId, string categoria)
        {
            return await _pacientesRepository.DeletarNivelDificuldadeAsync(pacienteId, categoria);
        }
    }
}
