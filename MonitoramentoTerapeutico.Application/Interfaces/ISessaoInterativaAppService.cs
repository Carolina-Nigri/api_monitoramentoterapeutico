using MonitoramentoTerapeutico.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application.Interfaces
{
    public interface ISessaoInterativaAppService
    {
        Task SalvarSessaoInterativa(SessaoInterativaDto sessao);
        Task<List<SessaoInterativaDto>> BuscarSessoesInterativasPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null);
        Task<List<SessaoInterativaDto>> BuscarSessoesInterativasPorUsuario(string usuarioId, DateTime? dataInicio = null, DateTime? dataFim = null);
    }
}
