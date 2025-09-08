using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class SessaoInterativaTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<SessaoInterativaEntity, SessaoInterativa> sessaoInterativaConverter) : ISessaoInterativaRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<SessaoInterativaEntity, SessaoInterativa> _sessaoInterativaConverter = sessaoInterativaConverter;

        public async Task SalvarSessaoInterativa(SessaoInterativa sessao)
        {
            try
            {
                var sessaoEntity = _sessaoInterativaConverter.Convert(sessao);
                await _database.InserirEntidadeAsync(typeof(SessaoInterativaEntity).Name, sessaoEntity);
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                            { "Método", "SalvarSessaoInterativa"}
                      });

                throw new Exception("Erro ao salvar sessão interativa.", ex);
            }
        }

        public async Task<bool> DeletarTodasSessoesInterativasPorPacienteAsync(string pacienteId)
        {
            try
            {
                var sessoes = await _database.BuscarTodasEntidadesAsync<SessaoInterativaEntity>(
                    nameof(SessaoInterativaEntity),
                    cp => cp.RowKey == pacienteId);

                if ( sessoes != null && sessoes.Count > 0 )
                {
                    foreach ( var sessao in sessoes )
                    {
                        await _database.DeletarEntidadeAsync(nameof(SessaoInterativaEntity), sessao);
                    }
                }

                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarTodasSessoesInterativasPorPacienteAsync" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao deletar sessões interativas.", ex);
            }
        }
    }
}
