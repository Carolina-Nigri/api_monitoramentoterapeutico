using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class HabilidadesTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<HabilidadeEntity, Habilidade> habilidadeConverter,
        ITwoWayConverter<HabilidadeAvaliadaEntity, HabilidadeAvaliada> habilidadeAvaliadaConverter) : IHabilidadesRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<HabilidadeEntity, Habilidade> _habilidadeConverter = habilidadeConverter;
        private readonly ITwoWayConverter<HabilidadeAvaliadaEntity, HabilidadeAvaliada> _habilidadeAvaliadaConverter = habilidadeAvaliadaConverter;

        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<HabilidadeEntity>(
                    typeof(HabilidadeEntity).Name
                );

                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }

                List<Habilidade> habilidades = new List<Habilidade>();
                listaEntities.ForEach(h => habilidades.Add(_habilidadeConverter.Convert(h)));
                return habilidades;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                            { "Método", "BuscarListaHabilidades"}
                      });

                throw new Exception("Erro ao buscar lista de habilidades.", ex);
            }
        }

        public async Task SalvarListaHabilidadesAvaliadas(List<HabilidadeAvaliada> listaHabilidades)
        {
            try
            {
                await _database.InserirEntidadesEmLoteAsync(
                    typeof(HabilidadeAvaliadaEntity).Name,
                    listaHabilidades.ConvertAll(h => _habilidadeAvaliadaConverter.Convert(h))
                );
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                            { "Método", "SalvarListaHabilidadesAvaliadas"}
                      });
                throw new Exception("Erro ao salvar lista de habilidades avaliadas.", ex);
            }
        }

        public async Task<List<string>> BuscarListaCategoriasHabilidadesAsync()
        {
            try
            {
                var categorias = await _database.BuscarValoresDistintosAsync<HabilidadeEntity>(
                    typeof(HabilidadeEntity).Name,
                    "RowKey"
                );

                if (categorias == null || categorias.Count == 0)
                {
                    return [];
                }

                return categorias;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarCategoriasHabilidadesAsync"}
                    });

                throw new Exception("Erro ao buscar categorias de habilidades.", ex);
            }
        }

        public async Task<bool> DeletarTodasHabilidadesAvaliadasPorPacienteAsync(string pacienteId)
        {
            try
            {
                var habilidades = await _database.BuscarTodasEntidadesAsync<HabilidadeAvaliadaEntity>(
                    nameof(HabilidadeAvaliadaEntity),
                    cp => cp.PacienteId == pacienteId);

                if ( habilidades != null && habilidades.Count > 0 )
                {
                    foreach ( var habilidade in habilidades )
                    {
                        await _database.DeletarEntidadeAsync(nameof(HabilidadeAvaliadaEntity), habilidade);
                    }
                }

                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                         { "Método", "DeletarTodasHabilidadesAvaliadasPorPacienteAsync" },
                         { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao deletar habilidades avaliadas.", ex);
            }
        }

        public async Task<List<HabilidadeAvaliada>> BuscarHabilidadesAvaliadasPorSessaoAsync(string sessaoId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<HabilidadeAvaliadaEntity>(
                    nameof(HabilidadeAvaliadaEntity),
                    h => h.PartitionKey == sessaoId
                );

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return new List<HabilidadeAvaliada>();
                }

                var habilidadesAvaliadas = new List<HabilidadeAvaliada>();
                listaEntities.ForEach(h => habilidadesAvaliadas.Add(_habilidadeAvaliadaConverter.Convert(h)));
                return habilidadesAvaliadas;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarHabilidadesAvaliadasPorSessaoAsync"},
                        { "SessaoId", sessaoId }
                    });

                throw new Exception("Erro ao buscar habilidades avaliadas por sessão.", ex);
            }
        }

        public async Task<List<HabilidadeAvaliada>> BuscarHabilidadesAvaliadasPorPacienteAsync(string pacienteId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<HabilidadeAvaliadaEntity>(
                    nameof(HabilidadeAvaliadaEntity),
                    h => h.PacienteId == pacienteId
                );

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return new List<HabilidadeAvaliada>();
                }

                var habilidadesAvaliadas = new List<HabilidadeAvaliada>();
                listaEntities.ForEach(h => habilidadesAvaliadas.Add(_habilidadeAvaliadaConverter.Convert(h)));
                return habilidadesAvaliadas;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarHabilidadesAvaliadasPorPacienteAsync"},
                        { "PacienteId", pacienteId }
                    });

                throw new Exception("Erro ao buscar habilidades avaliadas por paciente.", ex);
            }
        }
    }
}
