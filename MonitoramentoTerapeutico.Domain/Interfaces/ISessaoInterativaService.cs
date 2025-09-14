using MonitoramentoTerapeutico.Domain.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface ISessaoInterativaService
    {
        Task SalvarSessaoInterativa(SessaoInterativa sessao);
        Task<bool> DeletarTodasSessoesInterativasPorPacienteAsync(string pacienteId);
    }
}
