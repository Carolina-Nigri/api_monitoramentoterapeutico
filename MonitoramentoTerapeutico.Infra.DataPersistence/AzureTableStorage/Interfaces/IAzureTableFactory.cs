using Azure.Data.Tables;
using Azure.Data.Tables.Models;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces
{
    public interface IAzureTableFactory
    {
        TableClient ObterTabela(string nomeTabela);

        Task<TableItem> CriarTabelaAsync(string nomeTabela);
    }
}
