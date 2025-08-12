using Microsoft.AspNetCore.Mvc;
using MonitoramentoTerapeutico.Domain.Models;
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

        [HttpGet("listar-pacientes")]
        public List<Paciente> ListarPacientes([FromQuery] string usuarioId)
        {
            return new List<Paciente>
            {
                new Paciente
                {
                    Id = "1",
                    TerapeutaId = "terapeuta1",
                    Nome = "João da Silva",
                    DataNascimento = "1990-01-01",
                    Diagnostico = "Ansiedade",
                    Observacoes = "Paciente em tratamento desde 2022.",
                    DataCadastro = DateTime.UtcNow,
                    Ativo = true
                },
                new Paciente
                {
                    Id = "2",
                    TerapeutaId = "terapeuta2",
                    Nome = "Eduardo da Silva",
                    DataNascimento = "1990-01-01",
                    Diagnostico = "Ansiedade",
                    Observacoes = "Paciente em tratamento desde 2022.",
                    DataCadastro = DateTime.UtcNow,
                    Ativo = true
                },
            };
        }
    }
}
