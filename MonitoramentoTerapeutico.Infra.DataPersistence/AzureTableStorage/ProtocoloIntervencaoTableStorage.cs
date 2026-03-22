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
    public class ProtocoloIntervencaoTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<ProtocoloIntervencaoEntity, ProtocoloIntervencao> protocoloConverter) : IProtocoloIntervencaoRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<ProtocoloIntervencaoEntity, ProtocoloIntervencao> _protocoloConverter = protocoloConverter;

        public async Task<bool> CriarProtocoloAsync(ProtocoloIntervencao protocolo)
        {
            try
            {
                var entity = _protocoloConverter.Convert(protocolo);
                await _database.InserirEntidadeAsync(nameof(ProtocoloIntervencaoEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarProtocoloAsync" },
                        { "Protocolo", JsonSerializer.Serialize(protocolo) }
                    });
                throw new Exception("Erro ao criar protocolo de intervenção.", ex);
            }
        }

        public async Task<bool> AtualizarProtocoloAsync(ProtocoloIntervencao protocolo)
        {
            try
            {
                var entity = _protocoloConverter.Convert(protocolo);
                await _database.AtualizarEntidadeAsync(nameof(ProtocoloIntervencaoEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarProtocoloAsync" },
                        { "Protocolo", JsonSerializer.Serialize(protocolo) }
                    });
                throw new Exception("Erro ao atualizar protocolo de intervenção.", ex);
            }
        }

        public async Task<bool> DeletarProtocoloAsync(string id)
        {
            try
            {
                // Excluir todas as habilidades relacionadas ao protocolo
                var habilidades = await _database.BuscarTodasEntidadesAsync<HabilidadeEntity>(
                    nameof(HabilidadeEntity),
                    h => h.PartitionKey == id);

                if (habilidades != null && habilidades.Count > 0)
                {
                    foreach (var habilidade in habilidades)
                    {
                        await _database.DeletarEntidadeAsync(nameof(HabilidadeEntity), habilidade);
                    }
                }

                // Excluir todas as categorias relacionadas ao protocolo
                var categorias = await _database.BuscarTodasEntidadesAsync<CategoriaEntity>(
                    nameof(CategoriaEntity),
                    c => c.PartitionKey == id);

                if (categorias != null && categorias.Count > 0)
                {
                    foreach (var categoria in categorias)
                    {
                        await _database.DeletarEntidadeAsync(nameof(CategoriaEntity), categoria);
                    }
                }

                // Excluir o protocolo
                await _database.DeletarEntidadeAsync(
                    nameof(ProtocoloIntervencaoEntity),
                    new ProtocoloIntervencaoEntity
                    {
                        PartitionKey = "ProtocoloIntervencao",
                        RowKey = id
                    });
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarProtocoloAsync" },
                        { "Id", id }
                    });
                throw new Exception("Erro ao deletar protocolo de intervenção.", ex);
            }
        }

        public async Task<ProtocoloIntervencao> ObterProtocoloPorIdAsync(string id)
        {
            try
            {
                var entity = await _database.BuscarEntidadeAsync<ProtocoloIntervencaoEntity>(
                    nameof(ProtocoloIntervencaoEntity), 
                    "ProtocoloIntervencao", 
                    id);
                
                if (entity == null)
                    return null;

                return _protocoloConverter.Convert(entity);
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterProtocoloPorIdAsync" },
                        { "Id", id }
                    });
                throw new Exception("Erro ao obter protocolo de intervenção.", ex);
            }
        }

        public async Task<List<ProtocoloIntervencao>> ListarProtocolosAsync()
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<ProtocoloIntervencaoEntity>(
                    nameof(ProtocoloIntervencaoEntity)
                );

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return new List<ProtocoloIntervencao>();
                }

                List<ProtocoloIntervencao> protocolos = new List<ProtocoloIntervencao>();
                listaEntities.ForEach(p => protocolos.Add(_protocoloConverter.Convert(p)));
                return protocolos;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarProtocolosAsync" }
                    });
                throw new Exception("Erro ao listar protocolos de intervenção.", ex);
            }
        }
    }
}
