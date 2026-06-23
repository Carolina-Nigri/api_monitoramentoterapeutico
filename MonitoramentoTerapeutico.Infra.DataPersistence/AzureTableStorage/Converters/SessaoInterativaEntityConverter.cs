using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Text.Json;
using System.Collections.Generic;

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
                ProtocoloIds = !string.IsNullOrEmpty(source.ProtocoloIds)
                    ? JsonSerializer.Deserialize<List<string>>(source.ProtocoloIds) ?? new List<string>()
                    : new List<string>(),
                DataHora = source.DataHora,
                Habilidades = null // Preenchido no service
            };
        }

        public SessaoInterativaEntity Convert(SessaoInterativa source)
        {
            return new SessaoInterativaEntity
            {
                PartitionKey = source.Id,
                RowKey = source.PacienteId,
                UsuarioId = source.UsuarioId,
                ProtocoloIds = source.ProtocoloIds != null && source.ProtocoloIds.Count > 0
                    ? JsonSerializer.Serialize(source.ProtocoloIds)
                    : "[]",
                DataHora = source.DataHora
            };
        }
    }
}
