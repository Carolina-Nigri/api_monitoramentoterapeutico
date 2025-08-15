using Microsoft.ApplicationInsights;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;

namespace MonitoramentoTerapeutico.Shared
{
    public class ApplicationInsightsLogger(TelemetryClient appInsightsClient) : IApplicationLogger
    {
        private readonly TelemetryClient _appInsightsClient = appInsightsClient;

        public void RegistrarEvento(string nomeEvento, IDictionary<string, string> payload = null)
        {
            _appInsightsClient.TrackEvent("[API] " + nomeEvento, payload);
        }

        public void RegistrarException(Exception exception, IDictionary<string, string> payload = null)
        {
            _appInsightsClient.TrackException(exception, payload);
        }
    }
}