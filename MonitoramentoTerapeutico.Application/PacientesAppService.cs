using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class PacientesAppService(
        IPacientesService pacientesService,
        IMapper mapper) : IPacientesAppService
    {
        private readonly IPacientesService _pacientesService = pacientesService;
        private readonly IMapper _mapper = mapper;

        public async Task<bool> AtualizarPaciente(Paciente paciente)
        {
            return await _pacientesService.AtualizarPaciente(paciente);
        }

        public async Task<bool> CriarPaciente(Paciente paciente)
        {
            paciente.Id = System.Guid.NewGuid().ToString();
            paciente.Ativo = true;
            paciente.DataCadastro = System.DateTime.UtcNow;
            var senhaJogo = $"{paciente.NomeUsuario}@123";
            paciente.SenhaJogo = HashUtils.GerarHashSha256(senhaJogo);

            return await _pacientesService.CriarPaciente(paciente);
        }

        public async Task<bool> DeletarPaciente(string pacienteId, string terapeutaId)
        {
            return await _pacientesService.DeletarPaciente(pacienteId, terapeutaId);
        }

        public async Task<List<PacienteDto>> ListarPacientes(string idUsuario, bool ehCuidador = false)
        {
            var pacientes = await _pacientesService.ListarPacientes(idUsuario, ehCuidador);
            return _mapper.Map<List<PacienteDto>>(pacientes);
        }

        public async Task<PacienteDto> ObterPacientePorId(string pacienteId, string terapeutaId)
        {
            var paciente = await _pacientesService.ObterPacientePorId(pacienteId, terapeutaId);
            return _mapper.Map<PacienteDto>(paciente);
        }
    }
}
