using Microsoft.ApplicationInsights;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;

namespace MonitoramentoTerapeutico.Shared
{
    public class ApplicationInsightsLogger : IApplicationLogger
    {
        private readonly TelemetryClient _appInsightsClient;

        public ApplicationInsightsLogger(TelemetryClient appInsightsClient)
        {
            _appInsightsClient = appInsightsClient;
        }

        public void RegistrarEvento(string nomeEvento, IDictionary<string, string> payload = null)
        {
            _appInsightsClient.TrackEvent(nomeEvento, payload);
        }

        public void RegistrarException(Exception exception, IDictionary<string, string> payload = null)
        {
            _appInsightsClient.TrackException(exception, payload);
        }
    }
}