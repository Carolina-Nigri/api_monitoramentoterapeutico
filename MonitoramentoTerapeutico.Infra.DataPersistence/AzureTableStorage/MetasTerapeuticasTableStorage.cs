using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class MetasTerapeuticasTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<MetaTerapeuticaEntity, MetaTerapeutica> metaTerapeuticaConverter) : IMetasTerapeuticasRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<MetaTerapeuticaEntity, MetaTerapeutica> _metaTerapeuticaConverter = metaTerapeuticaConverter;

        public async Task<bool> CriarMetaTerapeuticaAsync(MetaTerapeutica meta)
        {
            try
            {
                var entity = _metaTerapeuticaConverter.Convert(meta);
                await _database.InserirEntidadeAsync(nameof(MetaTerapeuticaEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarMetaTerapeuticaAsync" },
                        { "Meta", JsonSerializer.Serialize(meta) }
                    });
                throw new Exception("Erro ao criar meta terapêutica.", ex);
            }
        }

        public async Task<bool> AtualizarMetaTerapeuticaAsync(MetaTerapeutica meta)
        {
            try
            {
                var entity = _metaTerapeuticaConverter.Convert(meta);
                await _database.AtualizarEntidadeAsync(nameof(MetaTerapeuticaEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarMetaTerapeuticaAsync" },
                        { "Meta", JsonSerializer.Serialize(meta) }
                    });
                throw new Exception("Erro ao atualizar meta terapêutica.", ex);
            }
        }

        public async Task<bool> DeletarMetaTerapeuticaAsync(string id, string pacienteId)
        {
            try
            {
                await _database.DeletarEntidadeAsync(
                    nameof(MetaTerapeuticaEntity),
                    new MetaTerapeuticaEntity
                    {
                        PartitionKey = id,
                        RowKey = pacienteId
                    });
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarMetaTerapeuticaAsync" },
                        { "Id", id },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao deletar meta terapêutica.", ex);
            }
        }

        public async Task<MetaTerapeutica> ObterMetaTerapeuticaPorIdAsync(string id, string pacienteId)
        {
            try
            {
                var entity = await _database.BuscarEntidadeAsync<MetaTerapeuticaEntity>(
                    nameof(MetaTerapeuticaEntity), id, pacienteId);
                
                if (entity == null)
                    return null;

                return _metaTerapeuticaConverter.Convert(entity);
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterMetaTerapeuticaPorIdAsync" },
                        { "Id", id },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao obter meta terapêutica.", ex);
            }
        }

        public async Task<List<MetaTerapeutica>> ListarMetasTerapeuticasPorPacienteAsync(string pacienteId)
        {
            try
            {
                var entities = await _database.BuscarTodasEntidadesAsync<MetaTerapeuticaEntity>(
                    nameof(MetaTerapeuticaEntity),
                    meta => meta.RowKey == pacienteId);

                if (entities == null || entities.Count == 0)
                    return new List<MetaTerapeutica>();

                return entities.Select(entity => _metaTerapeuticaConverter.Convert(entity)).ToList();
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarMetasTerapeuticasPorPacienteAsync" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao listar metas terapêuticas por paciente.", ex);
            }
        }
    }
}