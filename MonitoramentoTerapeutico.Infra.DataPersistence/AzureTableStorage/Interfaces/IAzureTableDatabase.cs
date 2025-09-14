using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces
{
    public interface IAzureTableDatabase
    {
        Task<Response> InserirEntidadeAsync(string nomeTabela, ITableEntity entidade);

        Task<Response> InserirOuAtualizarEntidadeAsync(string nomeTabela, ITableEntity entidade);

        Task<Response> AtualizarEntidadeAsync(string nomeTabela, ITableEntity entidade);

        Task<Response> DeletarEntidadeAsync(string nomeTabela, ITableEntity entidade);

        Task<TEntity> BuscarEntidadeAsync<TEntity>(string nomeTabela, string partitionKey, string rowKey) where TEntity : class, ITableEntity;

        Task<List<TEntity>> BuscarTodasEntidadesAsync<TEntity>(string nomeTabela, Expression<Func<TEntity, bool>> query = null, IEnumerable<string> select = null) where TEntity : class, ITableEntity;

        Task<List<string>> BuscarValoresDistintosAsync<TEntity>(string nomeTabela, string propriedade, Expression<Func<TEntity, bool>> filtro = null) where TEntity : class, ITableEntity;

        Task<IReadOnlyList<Response>> InserirEntidadesEmLoteAsync(string nomeTabela, IEnumerable<ITableEntity> entidades);
    }
}
