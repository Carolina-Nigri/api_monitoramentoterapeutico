using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class SessaoInterativaEntityConverter : ITwoWayConverter<SessaoInterativaEntity, SessaoInterativa>
    {
        public SessaoInterativa Convert(SessaoInterativaEntity source)
        {
            return new SessaoInterativa
            {
                Id = source.PartitionKey,
                PacienteId = source.RowKey,
                UsuarioId = source.UsuarioId,
                ProtocoloId = source.ProtocoloId,
                DataHora = source.DataHora,
                Habilidades = null // Não salva no banco de sessao interativa
            };
        }

        public SessaoInterativaEntity Convert(SessaoInterativa source)
        {
            return new SessaoInterativaEntity
            {
                PartitionKey = source.Id,
                RowKey = source.PacienteId,
                UsuarioId = source.UsuarioId,
                ProtocoloId = source.ProtocoloId,
                DataHora = source.DataHora
            };
        }
    }
}
