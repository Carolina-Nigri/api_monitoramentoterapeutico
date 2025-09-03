using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IPacientesAppService
    {
        Task<bool> CriarPaciente(Paciente paciente);
        Task<bool> AtualizarPaciente(Paciente paciente);
        Task<bool> DeletarPaciente(string pacienteId, string terapeutaId);
        Task<PacienteDto> ObterPacientePorId(string pacienteId, string terapeutaId);
        Task<List<PacienteDto>> ListarPacientes(string idUsuario, bool ehCuidador = false);
        Task<bool> ValidarNomeUsuarioDoPaciente(string nomeUsuario);
        Task<List<UsuarioDto>> ObterCuidadoresPorIdPaciente(string pacienteId);
        Task<bool> AdicionarCuidadorAPaciente(string cuidadorId, string pacienteId);
        Task<bool> RemoverCuidadorDePaciente(string cuidadorId, string pacienteId);
        Task<List<NivelDificuldadeDto>> ObterNiveisDificuldadePorPaciente(string pacienteId);
        Task<NivelDificuldadeDto> CriarOuAtualizarNivelDificuldade(NivelDificuldade nivelDificuldade);
        Task<bool> DeletarNivelDificuldade(string pacienteId, string categoria);
    }
}
