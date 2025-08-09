using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Mime;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/pacientes")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class PacientesController
    {
        private readonly IApplicationLogger _logger;
        public PacientesController(IApplicationLogger logger)
        {
            _logger = logger;
        }

        [HttpGet("teste")]
        public object Teste()
        {
            _logger.RegistrarEvento("[API] Teste", new Dictionary<string, string>
            {
                { "Mensagem", "Teste de log" },
                { "DataHora", DateTime.UtcNow.ToString("o") }
            });
            return new { resposta = "API" };
        }
    }
}
