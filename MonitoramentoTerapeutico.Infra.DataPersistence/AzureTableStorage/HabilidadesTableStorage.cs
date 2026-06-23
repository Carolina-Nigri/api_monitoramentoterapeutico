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

        #region Habilidade
        public async Task<bool> CriarHabilidadeAsync(Habilidade habilidade)
        {
            try
            {
                if (habilidade == null || string.IsNullOrWhiteSpace(habilidade.Id))
                    return false;

                var entity = _habilidadeConverter.Convert(habilidade);
                await _database.InserirEntidadeAsync(nameof(HabilidadeEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarHabilidadeAsync" },
                        { "HabilidadeId", habilidade?.Id ?? "null" }
                    });
                throw new Exception("Erro ao criar habilidade.", ex);
            }
        }

        public async Task<bool> AtualizarHabilidadeAsync(Habilidade habilidade)
        {
            try
            {
                if (habilidade == null || string.IsNullOrWhiteSpace(habilidade.Id))
                    return false;

                var entity = _habilidadeConverter.Convert(habilidade);
                await _database.AtualizarEntidadeAsync(nameof(HabilidadeEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarHabilidadeAsync" },
                        { "HabilidadeId", habilidade?.Id ?? "null" }
                    });
                throw new Exception("Erro ao atualizar habilidade.", ex);
            }
        }

        public async Task<bool> DeletarHabilidadeAsync(string id, string protocoloId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(protocoloId))
                    return false;

                await _database.DeletarEntidadeAsync(
                    nameof(HabilidadeEntity),
                    new HabilidadeEntity
                    {
                        PartitionKey = protocoloId,
                        RowKey = id
                    });
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarHabilidadeAsync" },
                        { "HabilidadeId", id },
                        { "ProtocoloId", protocoloId }
                    });
                throw new Exception("Erro ao deletar habilidade.", ex);
            }
        }

        public async Task<Habilidade> ObterHabilidadePorIdAsync(string id, string protocoloId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(protocoloId))
                    return null;

                var entity = await _database.BuscarEntidadeAsync<HabilidadeEntity>(
                    nameof(HabilidadeEntity),
                    protocoloId,  // PartitionKey
                    id);          // RowKey

                return entity != null ? _habilidadeConverter.Convert(entity) : null;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterHabilidadePorIdAsync" },
                        { "HabilidadeId", id },
                        { "ProtocoloId", protocoloId }
                    });
                throw new Exception("Erro ao obter habilidade.", ex);
            }
        }

        public async Task<List<Habilidade>> ListarHabilidadesPorProtocoloAsync(string protocoloId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(protocoloId))
                    return new List<Habilidade>();

                var listaEntities = await _database.BuscarTodasEntidadesAsync<HabilidadeEntity>(
                    nameof(HabilidadeEntity),
                    h => h.PartitionKey == protocoloId);

                if (listaEntities == null || listaEntities.Count == 0)
                    return new List<Habilidade>();

                var habilidades = new List<Habilidade>();
                listaEntities.ForEach(h => habilidades.Add(_habilidadeConverter.Convert(h)));
                return habilidades;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarHabilidadesPorProtocoloAsync" },
                        { "ProtocoloId", protocoloId }
                    });
                throw new Exception("Erro ao listar habilidades por protocolo.", ex);
            }
        }

        public async Task<List<Habilidade>> ListarHabilidadesPorCategoriaAsync(string categoriaId, string protocoloId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(categoriaId) || string.IsNullOrWhiteSpace(protocoloId))
                    return new List<Habilidade>();

                var listaEntities = await _database.BuscarTodasEntidadesAsync<HabilidadeEntity>(
                    nameof(HabilidadeEntity),
                    h => h.PartitionKey == protocoloId && h.CategoriaId == categoriaId);

                if (listaEntities == null || listaEntities.Count == 0)
                    return new List<Habilidade>();

                var habilidades = new List<Habilidade>();
                listaEntities.ForEach(h => habilidades.Add(_habilidadeConverter.Convert(h)));
                return habilidades;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarHabilidadesPorCategoriaAsync" },
                        { "CategoriaId", categoriaId },
                        { "ProtocoloId", protocoloId }
                    });
                throw new Exception("Erro ao listar habilidades por categoria.", ex);
            }
        }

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
        #endregion

        #region HabilidadeAvaliada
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
        #endregion
    }
}
