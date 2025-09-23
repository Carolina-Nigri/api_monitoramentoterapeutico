using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface ISessaoInterativaService
    {
        Task SalvarSessaoInterativa(SessaoInterativa sessao);
        Task<bool> DeletarTodasSessoesInterativasPorPacienteAsync(string pacienteId);
        Task<List<SessaoInterativa>> BuscarSessoesInterativasPorPacienteAsync(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null);
        Task<List<SessaoInterativa>> BuscarSessoesInterativasPorUsuarioAsync(string usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null);
    }
}
