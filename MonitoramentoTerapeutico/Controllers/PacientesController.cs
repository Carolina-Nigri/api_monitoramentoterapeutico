using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace MonitoramentoTerapeutico.Controllers
{
    [Route("api/pacientes")]
    [Produces(MediaTypeNames.Application.Json)]
    [ApiController]
    public class PacientesController
    {
        public PacientesController()
        {
        }

        [HttpGet("teste")]
        public object Teste()
        {
            return new { resposta = "API" };
        }
    }
}
