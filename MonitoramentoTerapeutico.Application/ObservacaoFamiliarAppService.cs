using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Application
{
    public class ObservacaoFamiliarAppService(
        IObservacaoFamiliarService observacaoService,
        IUsuariosService usuariosService,
        IMapper mapper) : IObservacaoFamiliarAppService
    {
        private readonly IObservacaoFamiliarService _observacaoService = observacaoService;
        private readonly IUsuariosService _usuariosService = usuariosService;
        private readonly IMapper _mapper = mapper;

        public async Task<ObservacaoFamiliarDTO> SubmeterObservacao(SubmeterObservacaoDTO dto, string cuidadorId)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (string.IsNullOrWhiteSpace(cuidadorId))
                throw new ArgumentException("CuidadorId é obrigatório");

            if (string.IsNullOrWhiteSpace(dto.PacienteId))
                throw new ArgumentException("PacienteId é obrigatório");

            // ⚠️ IMPORTANTE: DateTime.Date remove a informação de UTC, por isso usar SpecifyKind
            var dataObservacao = DateTime.SpecifyKind(
                dto.DataObservacao?.Date ?? DateTime.UtcNow.Date,
                DateTimeKind.Utc
            );

            // Validar: não permitir data futura
            if (dataObservacao > DateTime.UtcNow.Date)
                throw new Exception("Não é permitido criar observações com data futura");

            // Validar: apenas uma observação por dia
            var observacaoExistente = await _observacaoService.BuscarPorPacienteEData(dto.PacienteId, dataObservacao);
            if (observacaoExistente != null)
                throw new Exception("Já existe uma observação registrada para este paciente nesta data");

            var observacao = new ObservacaoFamiliar
            {
                PacienteId = dto.PacienteId,
                CuidadorId = cuidadorId,
                DataObservacao = dataObservacao,
                DataCriacao = DateTime.UtcNow,
                QualidadeSono = dto.QualidadeSono,
                Humor = dto.Humor,
                Disposicao = dto.Disposicao,
                Agressividade = dto.Agressividade,
                Sociabilidade = dto.Sociabilidade,
                AlimentacaoApetite = dto.AlimentacaoApetite,
                SensibilidadeEstimulos = dto.SensibilidadeEstimulos,
                AdaptacaoMudancas = dto.AdaptacaoMudancas,
                ObservacaoNarrativa = dto.ObservacaoNarrativa
            };

            // Salvar e capturar o ID gerado
            var idGerado = await _observacaoService.SalvarObservacao(observacao);
            observacao.Id = idGerado;

            // Buscar cuidador para obter nome
            string cuidadorNome = null;
            try
            {
                var cuidador = await _usuariosService.BuscarDadosUsuario(cuidadorId);
                cuidadorNome = cuidador?.Nome;
            }
            catch
            {
                // Continuar sem nome do cuidador se houver erro
            }

            return MapearParaDTO(observacao, cuidadorNome);
        }

        public async Task<ObservacaoFamiliarDTO> AtualizarObservacao(string id, SubmeterObservacaoDTO dto, string cuidadorId)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id é obrigatório");

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var observacao = await _observacaoService.BuscarPorId(id);
            if (observacao == null)
                throw new Exception("Observação não encontrada");

            // Validar se o cuidador pode editar
            if (observacao.CuidadorId != cuidadorId)
                throw new Exception("Você não tem permissão para editar esta observação");

            // Validar: permitir editar apenas observações de hoje em UTC
            // Usa-se <= para permitir margem de timezone (diferença entre local e UTC)
            var umDiaAtras = DateTime.UtcNow.Date.AddDays(-1);
            if (observacao.DataObservacao.Date < umDiaAtras)
                throw new Exception("Não é permitido editar observações de mais de um dia atrás");

            // Atualizar campos (data e paciente não podem ser alterados)
            observacao.QualidadeSono = dto.QualidadeSono;
            observacao.Humor = dto.Humor;
            observacao.Disposicao = dto.Disposicao;
            observacao.Agressividade = dto.Agressividade;
            observacao.Sociabilidade = dto.Sociabilidade;
            observacao.AlimentacaoApetite = dto.AlimentacaoApetite;
            observacao.SensibilidadeEstimulos = dto.SensibilidadeEstimulos;
            observacao.AdaptacaoMudancas = dto.AdaptacaoMudancas;
            observacao.ObservacaoNarrativa = dto.ObservacaoNarrativa;
            observacao.DataUltimaAtualizacao = DateTime.UtcNow;

            await _observacaoService.AtualizarObservacao(observacao);

            string cuidadorNome = null;
            try
            {
                var cuidador = await _usuariosService.BuscarDadosUsuario(cuidadorId);
                cuidadorNome = cuidador?.Nome;
            }
            catch
            {
                // Continuar sem nome do cuidador se houver erro
            }

            return MapearParaDTO(observacao, cuidadorNome);
        }

        public async Task<ObservacaoFamiliarDTO> BuscarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id é obrigatório");

            var observacao = await _observacaoService.BuscarPorId(id);
            if (observacao == null)
                return null;

            string cuidadorNome = null;
            try
            {
                var cuidador = await _usuariosService.BuscarDadosUsuario(observacao.CuidadorId);
                cuidadorNome = cuidador?.Nome;
            }
            catch
            {
                // Continuar sem nome do cuidador se houver erro
            }

            return MapearParaDTO(observacao, cuidadorNome);
        }

        public async Task<List<ObservacaoFamiliarDTO>> ListarObservacoesPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                throw new ArgumentException("PacienteId é obrigatório");

            var observacoes = await _observacaoService.BuscarPorPaciente(pacienteId, dataInicio, dataFim);

            if (observacoes == null || observacoes.Count == 0)
                return new List<ObservacaoFamiliarDTO>();

            var dtos = new List<ObservacaoFamiliarDTO>();
            foreach (var obs in observacoes)
            {
                string cuidadorNome = null;
                try
                {
                    var cuidador = await _usuariosService.BuscarDadosUsuario(obs.CuidadorId);
                    cuidadorNome = cuidador?.Nome;
                }
                catch
                {
                    // Continuar sem nome do cuidador se houver erro
                }
                dtos.Add(MapearParaDTO(obs, cuidadorNome));
            }

            return dtos;
        }

        public async Task<ObservacaoFamiliarDTO> BuscarPorPacienteEData(string pacienteId, DateTime data)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                throw new ArgumentException("PacienteId é obrigatório");

            var observacao = await _observacaoService.BuscarPorPacienteEData(pacienteId, data);
            if (observacao == null)
                return null;

            string cuidadorNome = null;
            try
            {
                var cuidador = await _usuariosService.BuscarDadosUsuario(observacao.CuidadorId);
                cuidadorNome = cuidador?.Nome;
            }
            catch
            {
                // Continuar sem nome do cuidador se houver erro
            }

            return MapearParaDTO(observacao, cuidadorNome);
        }

        public async Task<bool> DeletarObservacao(string id, string cuidadorId)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id é obrigatório");

            var observacao = await _observacaoService.BuscarPorId(id);
            if (observacao == null)
                throw new Exception("Observação não encontrada");

            // Validar se o cuidador pode deletar
            if (observacao.CuidadorId != cuidadorId)
                throw new Exception("Você não tem permissão para deletar esta observação");

            return await _observacaoService.DeletarObservacao(id);
        }

        private ObservacaoFamiliarDTO MapearParaDTO(ObservacaoFamiliar obs, string cuidadorNome = null)
        {
            var dto = new ObservacaoFamiliarDTO
            {
                Id = obs.Id,
                PacienteId = obs.PacienteId,
                CuidadorId = obs.CuidadorId,
                CuidadorNome = cuidadorNome ?? obs.CuidadorId,
                DataObservacao = obs.DataObservacao,
                DataCriacao = obs.DataCriacao,
                QualidadeSono = obs.QualidadeSono,
                Humor = obs.Humor,
                Disposicao = obs.Disposicao,
                Agressividade = obs.Agressividade,
                Sociabilidade = obs.Sociabilidade,
                AlimentacaoApetite = obs.AlimentacaoApetite,
                SensibilidadeEstimulos = obs.SensibilidadeEstimulos,
                AdaptacaoMudancas = obs.AdaptacaoMudancas,
                ObservacaoNarrativa = obs.ObservacaoNarrativa,
                DataUltimaAtualizacao = obs.DataUltimaAtualizacao
            };

            return dto;
        }
    }
}
