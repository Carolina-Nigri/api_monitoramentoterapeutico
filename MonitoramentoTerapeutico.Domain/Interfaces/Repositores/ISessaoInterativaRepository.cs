using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces.Repositores
{
    public interface ISessaoInterativaRepository
    {
        Task SalvarSessaoInterativa(SessaoInterativa sessao);
        Task<bool> DeletarTodasSessoesInterativasPorPacienteAsync(string pacienteId);
    }
}
