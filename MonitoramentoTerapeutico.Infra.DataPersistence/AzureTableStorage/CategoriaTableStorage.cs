using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class CategoriaTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<CategoriaEntity, Categoria> categoriaConverter) : ICategoriaRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<CategoriaEntity, Categoria> _categoriaConverter = categoriaConverter;

        public async Task<bool> CriarCategoriaAsync(Categoria categoria)
        {
            try
            {
                var entity = _categoriaConverter.Convert(categoria);
                await _database.InserirEntidadeAsync(nameof(CategoriaEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarCategoriaAsync" },
                        { "Categoria", JsonSerializer.Serialize(categoria) }
                    });
                throw new Exception("Erro ao criar categoria.", ex);
            }
        }

        public async Task<bool> AtualizarCategoriaAsync(Categoria categoria)
        {
            try
            {
                var entity = _categoriaConverter.Convert(categoria);
                await _database.AtualizarEntidadeAsync(nameof(CategoriaEntity), entity);
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarCategoriaAsync" },
                        { "Categoria", JsonSerializer.Serialize(categoria) }
                    });
                throw new Exception("Erro ao atualizar categoria.", ex);
            }
        }

        public async Task<bool> DeletarCategoriaAsync(string id)
        {
            try
            {
                var categoria = await ObterCategoriaPorIdAsync(id);
                if (categoria == null)
                    return false;

                // Excluir todas as habilidades relacionadas a categoria
                var habilidades = await _database.BuscarTodasEntidadesAsync<HabilidadeEntity>(
                    nameof(HabilidadeEntity),
                    h => h.PartitionKey == categoria.ProtocoloId && h.CategoriaId == id);

                if (habilidades != null && habilidades.Count > 0)
                {
                    foreach (var habilidade in habilidades)
                    {
                        await _database.DeletarEntidadeAsync(nameof(HabilidadeEntity), habilidade);
                    }
                }

                // Excluir a categoria 
                await _database.DeletarEntidadeAsync(
                    nameof(CategoriaEntity),
                    new CategoriaEntity
                    {
                        PartitionKey = categoria.ProtocoloId,
                        RowKey = id
                    });
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarCategoriaAsync" },
                        { "Id", id }
                    });
                throw new Exception("Erro ao deletar categoria.", ex);
            }
        }

        public async Task<Categoria> ObterCategoriaPorIdAsync(string id)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<CategoriaEntity>(
                    nameof(CategoriaEntity)
                );

                if (listaEntities == null || listaEntities.Count == 0)
                    return null;

                var entity = listaEntities.Find(c => c.RowKey == id);
                if (entity == null)
                    return null;

                return _categoriaConverter.Convert(entity);
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterCategoriaPorIdAsync" },
                        { "Id", id }
                    });
                throw new Exception("Erro ao obter categoria.", ex);
            }
        }

        public async Task<List<Categoria>> ListarCategoriasAsync()
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<CategoriaEntity>(
                    nameof(CategoriaEntity)
                );

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return new List<Categoria>();
                }

                List<Categoria> categorias = new List<Categoria>();
                listaEntities.ForEach(c => categorias.Add(_categoriaConverter.Convert(c)));
                return categorias;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarCategoriasAsync" }
                    });
                throw new Exception("Erro ao listar categorias.", ex);
            }
        }

        public async Task<List<Categoria>> ListarCategoriasPorProtocoloAsync(string protocoloId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<CategoriaEntity>(
                    nameof(CategoriaEntity)
                );

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return new List<Categoria>();
                }

                List<Categoria> categorias = new List<Categoria>();
                listaEntities.ForEach(c => 
                {
                    if (c.PartitionKey == protocoloId)
                    {
                        categorias.Add(_categoriaConverter.Convert(c));
                    }
                });

                // Ordenar alfabeticamente por nome
                categorias.Sort((a, b) => a.Nome.CompareTo(b.Nome));
                
                return categorias;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarCategoriasPorProtocoloAsync" },
                        { "ProtocoloId", protocoloId }
                    });
                throw new Exception("Erro ao listar categorias por protocolo.", ex);
            }
        }
    }
}
