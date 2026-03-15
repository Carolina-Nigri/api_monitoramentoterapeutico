using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Domain
{
    public class MetasTerapeuticasService(IMetasTerapeuticasRepository metasTerapeuticasRepository) : IMetasTerapeuticasService
    {
        private readonly IMetasTerapeuticasRepository _metasTerapeuticasRepository = metasTerapeuticasRepository;

        public async Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeutica meta)
        {
            if (!await ValidarMetaTerapeuticaAsync(meta))
                return false;

            return await _metasTerapeuticasRepository.CriarMetaTerapeuticaAsync(meta);
        }

        public async Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeutica meta)
        {
            if (string.IsNullOrWhiteSpace(meta.Id))
                return false;

            if (!await ValidarMetaTerapeuticaAsync(meta))
                return false;

            var metaExistente = await _metasTerapeuticasRepository.ObterMetaTerapeuticaPorIdAsync(meta.Id, meta.PacienteId);
            if (metaExistente == null)
                return false;

            return await _metasTerapeuticasRepository.AtualizarMetaTerapeuticaAsync(meta);
        }

        public async Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(pacienteId))
                return false;

            var metaExistente = await _metasTerapeuticasRepository.ObterMetaTerapeuticaPorIdAsync(id, pacienteId);
            if (metaExistente == null)
                return false;

            return await _metasTerapeuticasRepository.DeletarMetaTerapeuticaAsync(id, pacienteId);
        }

        public async Task<List<MetaTerapeutica>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return new List<MetaTerapeutica>();

            return await _metasTerapeuticasRepository.ListarMetasTerapeuticasPorPacienteAsync(pacienteId);
        }

        public async Task<bool> DeletarTodasMetasTerapeuticasPorPacienteAsync(string pacienteId)
        {
            if (string.IsNullOrWhiteSpace(pacienteId))
                return false;

            try
            {
                var metas = await _metasTerapeuticasRepository.ListarMetasTerapeuticasPorPacienteAsync(pacienteId);
                
                foreach (var meta in metas)
                {
                    await _metasTerapeuticasRepository.DeletarMetaTerapeuticaAsync(meta.Id, meta.PacienteId);
                }
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ValidarMetaTerapeuticaAsync(MetaTerapeutica meta)
        {
            if (meta == null)
                return false;

            if (string.IsNullOrWhiteSpace(meta.PacienteId))
                return false;

            if (string.IsNullOrWhiteSpace(meta.CategoriaId))
                return false;

            if (string.IsNullOrWhiteSpace(meta.Descricao))
                return false;

            if (meta.Objetivo <= 0)
                return false;

            if (meta.DataInicio == default)
                return false;

            if (meta.DataConclusao.HasValue && meta.DataConclusao.Value < meta.DataInicio)
                return false;

            if (meta.Progresso.HasValue && (meta.Progresso.Value < 0 || meta.Progresso.Value > meta.Objetivo))
                return false;

            return await Task.FromResult(true);
        }
    }
}