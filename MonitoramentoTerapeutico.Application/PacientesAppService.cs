using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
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

        public async Task<bool> AtualizarPaciente(PacienteDto pacienteDto)
        {
            var paciente = _mapper.Map<Paciente>(pacienteDto);
            paciente.DataNascimento = DateUtils.FormatarDataNascimento(paciente.DataNascimento);
            return await _pacientesService.AtualizarPaciente(paciente);
        }

        public async Task<bool> CriarPaciente(PacienteDto pacienteDto)
        {
            var paciente = _mapper.Map<Paciente>(pacienteDto);
            paciente.Ativo = true;
            paciente.UsarJogosDigitais = pacienteDto.UsarJogosDigitais;
            paciente.DataCadastro = DateTime.UtcNow;
            paciente.DataNascimento = DateUtils.FormatarDataNascimento(paciente.DataNascimento);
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

        public async Task<bool> ValidarNomeUsuarioDoPaciente(string nomeUsuario)
        {
            return await _pacientesService.ValidarNomeUsuario(nomeUsuario);
        }

        public async Task<List<UsuarioDto>> ObterCuidadoresPorIdPaciente(string pacienteId)
        {
            var cuidadores = await _pacientesService.ObterCuidadoresPorIdPaciente(pacienteId);
            return _mapper.Map<List<UsuarioDto>>(cuidadores);
        }

        public async Task<bool> AdicionarCuidadorAPaciente(string cuidadorId, string pacienteId)
        {
            return await _pacientesService.AdicionarCuidadorAPaciente(cuidadorId, pacienteId);
        }

        public async Task<bool> RemoverCuidadorDePaciente(string cuidadorId, string pacienteId)
        {
            return await _pacientesService.RemoverCuidadorDePaciente(cuidadorId, pacienteId);
        }

        public async Task<List<NivelDificuldadeDto>> ObterNiveisDificuldadePorPaciente(string pacienteId)
        {
            var niveis = await _pacientesService.ObterNiveisDificuldadePorPaciente(pacienteId);
            return _mapper.Map<List<NivelDificuldadeDto>>(niveis);
        }

        public async Task<NivelDificuldadeDto> CriarOuAtualizarNivelDificuldade(NivelDificuldadeDto nivelDificuldadeDto)
        {
            var nivelDificuldade = _mapper.Map<NivelDificuldade>(nivelDificuldadeDto);
            var nivel = await _pacientesService.CriarOuAtualizarNivelDificuldade(nivelDificuldade);
            return _mapper.Map<NivelDificuldadeDto>(nivel);
        }

        public async Task<bool> DeletarNivelDificuldade(string pacienteId, string categoriaId)
        {
            return await _pacientesService.DeletarNivelDificuldade(pacienteId, categoriaId);
        }
    }
}
