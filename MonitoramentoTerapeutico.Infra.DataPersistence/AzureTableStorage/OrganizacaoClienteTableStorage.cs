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
    public class OrganizacaoClienteTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<OrganizacaoClienteEntity, OrganizacaoCliente> organizacaoConverter) : IOrganizacaoClienteRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<OrganizacaoClienteEntity, OrganizacaoCliente> _organizacaoConverter = organizacaoConverter;

        public async Task<bool> CriarOrganizacaoClienteAsync(OrganizacaoCliente organizacao)
        {
            try
            {
                await _database.InserirEntidadeAsync(
                    nameof(OrganizacaoClienteEntity),
                    _organizacaoConverter.Convert(organizacao));
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new System.Collections.Generic.Dictionary<string, string> {
                        { "Método", "CriarOrganizacaoClienteAsync" },
                        { "OrganizacaoId", JsonSerializer.Serialize(organizacao) }
                    });
                throw new Exception("Erro ao criar organização cliente.", ex);
            }
        }

        public async Task<OrganizacaoCliente> BuscarOrganizacaoPorClientId(string clientId)
        {
            try
            {
                var organizacaoEntity = await _database.BuscarTodasEntidadesAsync<OrganizacaoClienteEntity>(
                    nameof(OrganizacaoClienteEntity),
                    u => u.RowKey == clientId
                );

                if ( organizacaoEntity == null || organizacaoEntity.Count == 0 )
                {
                    return null;
                }
                return _organizacaoConverter.Convert(organizacaoEntity.FirstOrDefault());
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarOrganizacaoPorClientId" },
                        { "ClientId", clientId }
                    });
                throw new Exception("Erro ao buscar organização por id do cliente.", ex);
            }
        }

        public async Task<OrganizacaoCliente> BuscarOrganizacaoPorIdAsync(string id)
        {
            try
            {
                var organizacaoEntity = await _database.BuscarTodasEntidadesAsync<OrganizacaoClienteEntity>(
                    nameof(OrganizacaoClienteEntity),
                    u => u.PartitionKey == id
                );

                if ( organizacaoEntity == null || organizacaoEntity.Count == 0 )
                {
                    return null;
                }
                return _organizacaoConverter.Convert(organizacaoEntity.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarOrganizacaoPorIdAsync" },
                        { "OrganizacaoId", id }
                    });
                throw new Exception("Erro ao buscar organização por ID.", ex);
            }
        }

        public async Task<bool> AtualizarOrganizacaoClienteAsync(OrganizacaoCliente organizacao)
        {
            try
            {
                await _database.AtualizarEntidadeAsync(
                    nameof(OrganizacaoClienteEntity),
                    _organizacaoConverter.Convert(organizacao));
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarOrganizacaoClienteAsync" },
                        { "OrganizacaoId", organizacao?.Id ?? "N/A" }
                    });
                throw new Exception("Erro ao atualizar organização cliente.", ex);
            }
        }
    }
}
