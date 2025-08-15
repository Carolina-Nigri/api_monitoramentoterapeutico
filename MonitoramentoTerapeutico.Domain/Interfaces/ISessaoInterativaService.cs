using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain.Interfaces
{
    public interface ISessaoInterativaService
    {
        Task SalvarSessaoInterativa(SessaoInterativa sessao);
    }
}
