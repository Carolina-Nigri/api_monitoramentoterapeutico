using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class ObservacaoFamiliarTableStorage(
        IAzureTableDatabase database,
        ITwoWayConverter<ObservacaoFamiliarEntity, ObservacaoFamiliar> observacaoConverter,
        IApplicationLogger logger) : IObservacaoFamiliarRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly ITwoWayConverter<ObservacaoFamiliarEntity, ObservacaoFamiliar> _observacaoConverter = observacaoConverter;
        private readonly IApplicationLogger _logger = logger;

        public async Task<string> SalvarObservacao(ObservacaoFamiliar obs)
        {
            try
            {
                var entity = _observacaoConverter.Convert(obs);
                await _database.InserirEntidadeAsync(nameof(ObservacaoFamiliarEntity), entity);
                return entity.RowKey;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "SalvarObservacao" },
                        { "Observacao", JsonSerializer.Serialize(obs) },
                        { "ExceptionType", ex.GetType().Name },
                        { "InnerException", ex.InnerException?.Message ?? "N/A" }
                    });
                throw new Exception($"Erro ao salvar observação familiar: {ex.Message}", ex);
            }
        }

        public async Task<bool> AtualizarObservacao(ObservacaoFamiliar obs)
        {
            try
            {
                obs.DataUltimaAtualizacao = DateTime.UtcNow;
                await _database.AtualizarEntidadeAsync(nameof(ObservacaoFamiliarEntity), _observacaoConverter.Convert(obs));
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarObservacao" },
                        { "Observacao", JsonSerializer.Serialize(obs) }
                    });
                throw new Exception("Erro ao atualizar observação familiar.", ex);
            }
        }

        public async Task<ObservacaoFamiliar> BuscarPorId(string id)
        {
            try
            {
                // RowKey é diretamente o UUID, então busca é mais eficiente
                var listaEntities = await _database.BuscarTodasEntidadesAsync<ObservacaoFamiliarEntity>(
                    nameof(ObservacaoFamiliarEntity),
                    obs => obs.RowKey == id);

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return null;
                }

                return _observacaoConverter.Convert(listaEntities.First());
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarPorId" },
                        { "Id", id }
                    });
                throw new Exception("Erro ao buscar observação por ID.", ex);
            }
        }

        public async Task<List<ObservacaoFamiliar>> BuscarPorPaciente(string pacienteId, DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<ObservacaoFamiliarEntity>(
                    nameof(ObservacaoFamiliarEntity),
                    obs => obs.PartitionKey == pacienteId);

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return new List<ObservacaoFamiliar>();
                }

                if (dataInicio.HasValue)
                {
                    listaEntities = listaEntities.Where(obs => obs.DataObservacao >= dataInicio.Value).ToList();
                }

                if (dataFim.HasValue)
                {
                    listaEntities = listaEntities.Where(obs => obs.DataObservacao <= dataFim.Value).ToList();
                }

                return listaEntities
                    .OrderByDescending(x => x.DataObservacao)
                    .Select(obs => _observacaoConverter.Convert(obs))
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarPorPaciente" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao buscar observações do paciente.", ex);
            }
        }

        public async Task<ObservacaoFamiliar> BuscarPorPacienteEData(string pacienteId, DateTime data)
        {
            try
            {
                var dataIniciodia = data.Date;
                var dataFimdia = data.Date.AddDays(1).AddTicks(-1);

                var listaEntities = await _database.BuscarTodasEntidadesAsync<ObservacaoFamiliarEntity>(
                    nameof(ObservacaoFamiliarEntity),
                    obs => obs.PartitionKey == pacienteId);

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return null;
                }

                // Filtra por data em memória
                var observacaoDodia = listaEntities
                    .Where(obs => obs.DataObservacao >= dataIniciodia && obs.DataObservacao <= dataFimdia)
                    .FirstOrDefault();

                if (observacaoDodia == null)
                {
                    return null;
                }

                // Retorna a primeira já que pode haver múltiplas no mesmo dia
                return _observacaoConverter.Convert(observacaoDodia);
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarPorPacienteEData" },
                        { "PacienteId", pacienteId },
                        { "Data", data.ToString() }
                    });
                throw new Exception("Erro ao buscar observação por paciente e data.", ex);
            }
        }

        public async Task<bool> DeletarObservacao(string id)
        {
            try
            {
                // Buscar a observação para obter PartitionKey
                var obs = await BuscarPorId(id);
                if (obs == null)
                {
                    return false;
                }

                // RowKey é simplesmente o UUID (Id)
                var entity = new ObservacaoFamiliarEntity
                {
                    PartitionKey = obs.PacienteId,
                    RowKey = obs.Id
                };

                await _database.DeletarEntidadeAsync(nameof(ObservacaoFamiliarEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarObservacao" },
                        { "Id", id }
                    });
                throw new Exception("Erro ao deletar observação familiar.", ex);
            }
        }
    }
}
