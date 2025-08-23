using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class OrganizacaoClienteEntityConverter : ITwoWayConverter<OrganizacaoClienteEntity, OrganizacaoCliente>
    {
        public OrganizacaoCliente Convert(OrganizacaoClienteEntity source)
        {
            return new OrganizacaoCliente
            {
                Id = source.PartitionKey,
                ClientId = source.RowKey,
                Nome = source.Nome,
                ClientSecret = source.ClientSecret,
                AdministradorPrincipalId = source.AdministradorPrincipalId,
                Ativo = source.Ativo,
                DataCriacao = source.DataCriacao
            };
        }

        public OrganizacaoClienteEntity Convert(OrganizacaoCliente source)
        {
            return new OrganizacaoClienteEntity
            {
                PartitionKey = source.Id,
                RowKey = source.ClientId,
                Nome = source.Nome,
                ClientSecret = source.ClientSecret,
                AdministradorPrincipalId = source.AdministradorPrincipalId,
                Ativo = source.Ativo,
                DataCriacao = source.DataCriacao
            };
        }
    }
}
