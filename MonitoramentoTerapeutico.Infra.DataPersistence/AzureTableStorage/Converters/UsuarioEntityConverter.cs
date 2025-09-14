using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class UsuarioEntityConverter : ITwoWayConverter<UsuarioEntity, Usuario>
    {
        public Usuario Convert(UsuarioEntity source)
        {
            return new Usuario
            {
                Id = source.PartitionKey,
                NomeUsuario = source.RowKey,
                CriadorId = source.CriadorId,
                OrganizacaoId = source.OrganizacaoId,
                TerapeutaResponsavelId = source.TerapeutaResponsavelId,
                Nome = source.Nome,
                Email = source.Email,
                Telefone = source.Telefone,
                Senha = source.Senha,
                Tipo = source.Tipo,
                DataCriacao = source.DataCriacao,
                Ativo = source.Ativo
            };
        }

        public UsuarioEntity Convert(Usuario source)
        {
            return new UsuarioEntity
            {
                PartitionKey = source.Id,
                RowKey = source.NomeUsuario,
                CriadorId = source.CriadorId,
                OrganizacaoId = source.OrganizacaoId,
                TerapeutaResponsavelId = source.TerapeutaResponsavelId,
                Nome = source.Nome,
                Email = source.Email,
                Telefone = source.Telefone,
                Senha = source.Senha,
                Tipo = source.Tipo,
                DataCriacao = source.DataCriacao,
                Ativo = source.Ativo
            };
        }
    }
}
