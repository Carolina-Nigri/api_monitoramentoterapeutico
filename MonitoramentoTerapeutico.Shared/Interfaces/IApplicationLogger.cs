using System;
using System.Collections.Generic;

namespace MonitoramentoTerapeutico.Shared.Interfaces
{
    public interface IApplicationLogger
    {
        void RegistrarEvento(string nomeEvento, IDictionary<string, string> payload = null);

        void RegistrarException(Exception exception, IDictionary<string, string> payload = null);
    }
}
