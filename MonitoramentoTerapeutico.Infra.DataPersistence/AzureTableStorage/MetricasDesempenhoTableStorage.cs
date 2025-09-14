using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class MetricasDesempenhoTableStorage(
        IAzureTableDatabase database,
        ITwoWayConverter<MetricaDesempenhoEntity, MetricaDesempenho> metricasConverter,
        IApplicationLogger logger) : IMetricasDesempenhoRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly ITwoWayConverter<MetricaDesempenhoEntity, MetricaDesempenho> _metricaConverter = metricasConverter;
        private readonly IApplicationLogger _logger = logger;
    
        public async Task<bool> CriarMetricaDesempenhoAsync(MetricaDesempenho metrica)
        {
            try
            {
                await _database.InserirEntidadeAsync(nameof(MetricaDesempenhoEntity), _metricaConverter.Convert(metrica));
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarMetricaDesempenhoAsync" },
                        { "Métrica", JsonSerializer.Serialize(metrica) }
                    });
                throw new Exception("Erro ao criar metrica de desempenho.", ex);
            }
        }

        public async Task<bool> DeletarTodasMetricasPorPacienteAsync(string pacienteId)
        {
            try
            {
                var metricas = await _database.BuscarTodasEntidadesAsync<MetricaDesempenhoEntity>(
                    nameof(MetricaDesempenhoEntity),
                    cp => cp.RowKey == pacienteId);

                if ( metricas != null && metricas.Count > 0 )
                {
                    foreach ( var metrica in metricas )
                    {
                        await _database.DeletarEntidadeAsync(nameof(MetricaDesempenhoEntity), metrica);
                    }
                }

                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarTodasMetricasPorPacienteAsync" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao deletar métricas do paciente.", ex);
            }
        }

        public async Task<List<MetricaDesempenho>> ListarMetricasDesempenhoPorPacienteAsync(string pacienteId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<MetricaDesempenhoEntity>(
                    nameof(MetricaDesempenhoEntity),
                    pac => pac.RowKey == pacienteId);

                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }

                var metricas = new List<MetricaDesempenho>();
                listaEntities.ForEach(m => metricas.Add(_metricaConverter.Convert(m)));
                return metricas;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterIdsPacientePorIdCuidador" },
                        { "IdPaciente", pacienteId }
                    });
                throw new Exception("Erro ao listar métricas de paciente.", ex);
            }
        }
    }
}
