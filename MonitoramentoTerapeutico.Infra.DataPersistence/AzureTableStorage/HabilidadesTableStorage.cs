using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class HabilidadesTableStorage(
        IAzureTableDatabase database,
        ITwoWayConverter<HabilidadeEntity, Habilidade> habilidadeConverter) : IHabilidadesRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly ITwoWayConverter<HabilidadeEntity, Habilidade> _habilidadeConverter = habilidadeConverter;

        public async Task<List<Habilidade>> BuscarListaHabilidades()
        {
            var listaEntities = await _database.BuscarTodasEntidadesAsync<HabilidadeEntity>(
                typeof(HabilidadeEntity).Name
            );

            if (listaEntities == null || listaEntities.Count == 0)
            {
                return null;
            }

            List<Habilidade> habilidades = new List<Habilidade>();
            listaEntities.ForEach(h => habilidades.Add(_habilidadeConverter.Convert(h)));
            return habilidades;
        }
    }
}
