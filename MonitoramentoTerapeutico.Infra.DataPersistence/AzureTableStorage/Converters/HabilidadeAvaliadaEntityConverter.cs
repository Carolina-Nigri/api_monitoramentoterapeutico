using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Text.Json;
using System.Collections.Generic;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters
{
    public class HabilidadeAvaliadaEntityConverter : ITwoWayConverter<HabilidadeAvaliadaEntity, HabilidadeAvaliada>
    {
        public HabilidadeAvaliada Convert(HabilidadeAvaliadaEntity source)
        {
            return new HabilidadeAvaliada
            {
                SessaoId = source.PartitionKey,
                HabilidadeId = source.RowKey,
                PacienteId = source.PacienteId,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                Acertos = source.Acertos,
                Oportunidades = source.Oportunidades,
                DataHora = source.DataHora,
                NivelSuporte = !string.IsNullOrEmpty(source.NivelSuporte)
                    ? JsonSerializer.Deserialize<List<string>>(source.NivelSuporte) ?? new List<string>()
                    : new List<string>(),
                TipoReforco = !string.IsNullOrEmpty(source.TipoReforco)
                    ? JsonSerializer.Deserialize<List<string>>(source.TipoReforco) ?? new List<string>()
                    : new List<string>(),
                ComportamentoObservado = source.ComportamentoObservado,
                Generalizacao = source.Generalizacao,
                RecursoTerapeuticoId = source.RecursoTerapeuticoId
            };
        }

        public HabilidadeAvaliadaEntity Convert(HabilidadeAvaliada source)
        {
            return new HabilidadeAvaliadaEntity
            {
                PartitionKey = source.SessaoId,
                RowKey = source.HabilidadeId,
                PacienteId = source.PacienteId,
                CategoriaId = source.CategoriaId,
                ProtocoloId = source.ProtocoloId,
                Acertos = source.Acertos,
                Oportunidades = source.Oportunidades,
                DataHora = source.DataHora,
                NivelSuporte = source.NivelSuporte != null && source.NivelSuporte.Count > 0
                    ? JsonSerializer.Serialize(source.NivelSuporte)
                    : "[]",
                TipoReforco = source.TipoReforco != null && source.TipoReforco.Count > 0
                    ? JsonSerializer.Serialize(source.TipoReforco)
                    : "[]",
                ComportamentoObservado = source.ComportamentoObservado,
                Generalizacao = source.Generalizacao,
                RecursoTerapeuticoId = source.RecursoTerapeuticoId
            };
        }
    }
}
