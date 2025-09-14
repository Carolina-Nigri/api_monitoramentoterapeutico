using Azure;
using Azure.Data.Tables;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class AzureTableDatabase : IAzureTableDatabase
    {
        private readonly IAzureTableFactory _tableFactory;

        public AzureTableDatabase(IAzureTableFactory tableFactory)
        {
            _tableFactory = tableFactory;
        }

        public async Task<Response> InserirEntidadeAsync(string nomeTabela, ITableEntity entidade)
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            return await table.AddEntityAsync(entidade);
        }

        public async Task<Response> InserirOuAtualizarEntidadeAsync(string nomeTabela, ITableEntity entidade)
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            return await table.UpsertEntityAsync(entidade);
        }

        public async Task<Response> AtualizarEntidadeAsync(string nomeTabela, ITableEntity entidade)
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            return await table.UpdateEntityAsync(entidade, ETag.All);
        }

        public async Task<Response> DeletarEntidadeAsync(string nomeTabela, ITableEntity entidade)
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            return await table.DeleteEntityAsync(entidade.PartitionKey, entidade.RowKey);
        }

        public async Task<TEntity> BuscarEntidadeAsync<TEntity>(
            string nomeTabela,
            string partitionKey,
            string rowKey
        ) where TEntity : class, ITableEntity
        {
            var table = _tableFactory.ObterTabela(nomeTabela);

            var result = await table.GetEntityIfExistsAsync<TEntity>(partitionKey, rowKey);
            if ( result.HasValue )
            {
                return result.Value;
            }
            else
            {
                return null;
            }
        }

        public async Task<List<TEntity>> BuscarTodasEntidadesAsync<TEntity>(
            string nomeTabela,
            Expression<Func<TEntity, bool>> query = null,
            IEnumerable<string> select = null
        ) where TEntity : class, ITableEntity
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            var entities = new List<TEntity>();

            AsyncPageable<TEntity> queryResult;

            if ( query == null )
                queryResult = table.QueryAsync<TEntity>();
            else
                queryResult = table.QueryAsync(query, null, select);

            await foreach ( var item in queryResult )
            {
                entities.Add(item);
            }

            return entities;
        }

        public async Task<List<string>> BuscarValoresDistintosAsync<TEntity>(
            string nomeTabela,
            string propriedade,
            Expression<Func<TEntity, bool>> filtro = null
        ) where TEntity : class, ITableEntity
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            var valores = new HashSet<string>(); 

            AsyncPageable<TEntity> queryResult;

            if ( filtro == null )
                queryResult = table.QueryAsync<TEntity>(select: new[] { propriedade });
            else
                queryResult = table.QueryAsync(filtro, null, new[] { propriedade });

            await foreach ( var item in queryResult )
            {
                var valor = typeof(TEntity).GetProperty(propriedade)?.GetValue(item)?.ToString();
                if ( !string.IsNullOrEmpty(valor) )
                {
                    valores.Add(valor);
                }
            }

            return valores.ToList();
        }

        public async Task<IReadOnlyList<Response>> InserirEntidadesEmLoteAsync(string nomeTabela, IEnumerable<ITableEntity> entidades)
        {
            var table = _tableFactory.ObterTabela(nomeTabela);
            var responses = new List<Response>();

            var grupos = entidades.GroupBy(e => e.PartitionKey);

            foreach ( var grupo in grupos )
            {
                var batch = new List<TableTransactionAction>();
                foreach ( var entidade in grupo )
                {
                    batch.Add(new TableTransactionAction(TableTransactionActionType.Add, entidade));
                }

                foreach ( var lote in batch.Chunk(100) )
                {
                    var result = await table.SubmitTransactionAsync(lote);

                    foreach ( var response in result.Value )
                    {
                        responses.Add(response);
                    }
                }
            }

            return responses;
        }
    }
}