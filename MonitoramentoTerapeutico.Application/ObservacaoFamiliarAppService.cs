using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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

            var observacao = new ObservacaoFamiliar
            {
                Id = Guid.NewGuid().ToString(),
                PacienteId = dto.PacienteId,
                CuidadorId = cuidadorId,
                DataObservacao = dto.DataObservacao ?? DateTime.UtcNow.Date,
                DataCriacao = DateTime.UtcNow,
                QualidadeSono = dto.QualidadeSono,
                Humor = dto.Humor,
                Disposicao = dto.Disposicao,
                Agressividade = dto.Agressividade,
                Sociabilidade = dto.Sociabilidade,
                ObservacaoNarrativa = dto.ObservacaoNarrativa,
                ProgressoMetas = dto.ProgressoMetas != null ? JsonSerializer.Serialize(dto.ProgressoMetas) : null
            };

            var id = await _observacaoService.SalvarObservacao(observacao);
            observacao.Id = id;

            // Buscar cuidador para obter nome
            string cuidadorNome = null;
            try
            {
                var cuidador = await _usuariosService.BuscarDadosUsuario(cuidadorId);
                cuidadorNome = cuidador?.Nome;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro ao buscar dados do cuidador {cuidadorId}: {ex.Message}");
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

            // Atualizar campos
            observacao.QualidadeSono = dto.QualidadeSono;
            observacao.Humor = dto.Humor;
            observacao.Disposicao = dto.Disposicao;
            observacao.Agressividade = dto.Agressividade;
            observacao.Sociabilidade = dto.Sociabilidade;
            observacao.ObservacaoNarrativa = dto.ObservacaoNarrativa;
            observacao.ProgressoMetas = dto.ProgressoMetas != null ? JsonSerializer.Serialize(dto.ProgressoMetas) : null;
            observacao.DataUltimaAtualizacao = DateTime.UtcNow;

            await _observacaoService.AtualizarObservacao(observacao);

            string cuidadorNome = null;
            try
            {
                var cuidador = await _usuariosService.BuscarDadosUsuario(cuidadorId);
                cuidadorNome = cuidador?.Nome;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro ao buscar dados do cuidador {cuidadorId}: {ex.Message}");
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
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro ao buscar dados do cuidador {observacao.CuidadorId}: {ex.Message}");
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
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Erro ao buscar dados do cuidador {obs.CuidadorId}: {ex.Message}");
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
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erro ao buscar dados do cuidador {observacao.CuidadorId}: {ex.Message}");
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
            var progressoMetas = string.IsNullOrEmpty(obs.ProgressoMetas)
                ? new Dictionary<string, string>()
                : JsonSerializer.Deserialize<Dictionary<string, string>>(obs.ProgressoMetas) ?? new Dictionary<string, string>();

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
                ObservacaoNarrativa = obs.ObservacaoNarrativa,
                ProgressoMetas = progressoMetas,
                DataUltimaAtualizacao = obs.DataUltimaAtualizacao
            };

            Console.WriteLine($"🔍 Backend DTO Mapeado: Id={dto.Id}, CuidadorNome={dto.CuidadorNome}, DataObservacao={dto.DataObservacao}, DataCriacao={dto.DataCriacao}");

            return dto;
        }
    }
}
