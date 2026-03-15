using MonitoramentoTerapeutico.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface IPacientesAppService
    {
        Task<bool> CriarPaciente(PacienteDto paciente);
        Task<bool> AtualizarPaciente(PacienteDto paciente);
        Task<bool> DeletarPaciente(string pacienteId, string terapeutaId);
        Task<PacienteDto> ObterPacientePorId(string pacienteId, string terapeutaId);
        Task<List<PacienteDto>> ListarPacientes(string idUsuario, bool ehCuidador = false);
        Task<bool> ValidarNomeUsuarioDoPaciente(string nomeUsuario);
        Task<List<UsuarioDto>> ObterCuidadoresPorIdPaciente(string pacienteId);
        Task<bool> AdicionarCuidadorAPaciente(string cuidadorId, string pacienteId);
        Task<bool> RemoverCuidadorDePaciente(string cuidadorId, string pacienteId);
        Task<List<NivelDificuldadeDto>> ObterNiveisDificuldadePorPaciente(string pacienteId);
        Task<NivelDificuldadeDto> CriarOuAtualizarNivelDificuldade(NivelDificuldadeDto nivelDificuldade);
        Task<bool> DeletarNivelDificuldade(string pacienteId, string categoriaId);
    }
}
