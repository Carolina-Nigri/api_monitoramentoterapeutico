using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface IPacientesService
    {
        Task<bool> CriarPaciente(Paciente paciente);
        Task<bool> AtualizarPaciente(Paciente paciente);
        Task<bool> DeletarPaciente(string pacienteId, string terapeutaId);
        Task<Paciente> ObterPacientePorId(string pacienteId, string terapeutaId);
        Task<List<Paciente>> ListarPacientes(string usuarioId, bool ehCuidador);
        Task<bool> ValidarNomeUsuario(string nomeUsuario);
        Task<Paciente> BuscarPacientePorNomeUsuario(string nomeUsuario);
        Task<List<Usuario>> ObterCuidadoresPorIdPaciente(string pacienteId);
        Task<bool> AdicionarCuidadorAPaciente(string cuidadorId, string pacienteId);
        Task<bool> RemoverCuidadorDePaciente(string cuidadorId, string pacienteId);

        #region NiveisDificuldade
        Task<List<NivelDificuldade>> ObterNiveisDificuldadePorPaciente(string pacienteId);
        Task<NivelDificuldade> CriarOuAtualizarNivelDificuldade(NivelDificuldade nivelDificuldade);
        Task<bool> DeletarNivelDificuldade(string pacienteId, string categoriaId);
        #endregion

        #region DeleçãoEmLote
        Task<bool> DeletarTodasRelacoesCuidadorPaciente(string pacienteId);
        Task<bool> DeletarTodosNiveisDificuldadePorPaciente(string pacienteId);
        #endregion
    }
}
