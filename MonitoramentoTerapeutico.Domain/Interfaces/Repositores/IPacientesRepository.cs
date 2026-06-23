using MonitoramentoTerapeutico.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface IPacientesRepository
    {
        Task<bool> CriarPacienteAsync(Paciente paciente);
        Task<bool> AtualizarPacienteAsync(Paciente paciente);
        Task<bool> DeletarPacienteAsync(string pacienteId, string terapeutaId);
        Task<Paciente> ObterPacientePorId(string pacienteId, string terapeutaId);
        Task<List<string>> ObterIdsPacientePorIdCuidador(string cuidadorId);
        Task<List<Paciente>> ListarPacientesPorIdTerapeuta(string usuarioId);
        Task<List<Paciente>> BuscarListaPacientesPorListaDeIds(List<string> pacienteIds);
        Task<bool> ValidarNomeUsuarioAsync(string nomeUsuario);
        Task<Paciente> BuscarPacientePorNomeUsuario(string nomeUsuario);
        Task<List<string>> ObterIdsCuidadoresPorIdPaciente(string pacienteId);
        Task<bool> AdicionarCuidadorAPacienteAsync(string cuidadorId, string pacienteId);
        Task<bool> RemoverCuidadorDePacienteAsync(string cuidadorId, string pacienteId);
        Task<List<NivelDificuldade>> ObterNiveisDificuldadePorPacienteAsync(string pacienteId);
        Task<NivelDificuldade> CriarOuAtualizarNivelDificuldadeAsync(NivelDificuldade nivelDificuldade);
        Task<bool> DeletarNivelDificuldadeAsync(string pacienteId, string categoriaId);
        Task<bool> DeletarTodasRelacoesCuidadorPacienteAsync(string pacienteId);
        Task<bool> DeletarTodosNiveisDificuldadePorPacienteAsync(string pacienteId);
    }
}
