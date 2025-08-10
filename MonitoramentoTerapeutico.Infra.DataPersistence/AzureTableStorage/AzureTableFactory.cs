using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class AzureTableFactory : IAzureTableFactory
    {
        private readonly TableServiceClient _tableClient;


        public AzureTableFactory(TableServiceClient tableClient)
        {
            _tableClient = tableClient;
        }

        public async Task<TableItem> CriarTabelaAsync(string nomeTabela)
        {

            return await _tableClient.CreateTableIfNotExistsAsync(nomeTabela);
        }

        public TableClient ObterTabela(string nomeTabela)
        {
            return _tableClient.GetTableClient(nomeTabela);
        }
    }
}
