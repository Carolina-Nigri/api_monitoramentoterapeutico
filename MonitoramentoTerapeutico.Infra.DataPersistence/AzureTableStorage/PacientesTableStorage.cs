using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading.Tasks;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class PacientesTableStorage(
        IAzureTableDatabase database,
        ITwoWayConverter<PacienteEntity, Paciente> pacienteConverter,
        IApplicationLogger logger) : IPacientesRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly ITwoWayConverter<PacienteEntity, Paciente> _pacienteConverter = pacienteConverter;
        private readonly IApplicationLogger _logger = logger;

        public async Task<bool> AtualizarPacienteAsync(Paciente paciente)
        {
            try
            {
                await _database.AtualizarEntidadeAsync(nameof(PacienteEntity), _pacienteConverter.Convert(paciente));
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarPacienteAsync" },
                        { "Paciente", JsonSerializer.Serialize(paciente) }
                    });
                throw new Exception("Erro ao atualizar paciente.", ex);
            }
        }

        public async Task<bool> CriarPacienteAsync(Paciente paciente)
        {
            try
            {
                await _database.InserirEntidadeAsync(nameof(PacienteEntity), _pacienteConverter.Convert(paciente));
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarPacienteAsync" },
                        { "Paciente", JsonSerializer.Serialize(paciente) }
                    });
                throw new Exception("Erro ao criar paciente.", ex);
            }
        }

        public async Task<bool> DeletarPacienteAsync(string pacienteId, string terapeutaId)
        {
            try
            {
                await _database.DeletarEntidadeAsync(
                    nameof(PacienteEntity), 
                    new PacienteEntity { 
                        PartitionKey = pacienteId, 
                        RowKey = terapeutaId 
                    });
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarPacienteAsync" },
                        { "IdPaciente", pacienteId }
                    });
                throw new Exception("Erro ao deletar paciente.", ex);
            }
        }

        public async Task<List<Paciente>> ListarPacientesPorIdTerapeuta(string terapeutaId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<PacienteEntity>(
                    nameof(PacienteEntity),
                    pac => pac.RowKey == terapeutaId && pac.Ativo == true);
                
                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }

                var pacientes = new List<Paciente>();
                listaEntities.ForEach(pac => pacientes.Add(_pacienteConverter.Convert(pac)));

                return pacientes;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ListarPacientesPorIdTerapeuta" },
                        { "IdTerapeuta", terapeutaId }
                    });
                throw new Exception("Erro ao listar pacientes.", ex);
            }
        }

        public async Task<List<string>> ObterIdsPacientePorIdCuidador(string cuidadorId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<CuidadorPacienteEntity>(
                    nameof(CuidadorPacienteEntity),
                    pac => pac.PartitionKey == cuidadorId);

                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }

                return listaEntities.Select(e => e.RowKey).ToList();
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterIdsPacientePorIdCuidador" },
                        { "IdCuidador", cuidadorId }
                    });
                throw new Exception("Erro ao resgatar pacientes por cuidador.", ex);
            }
        }

        public async Task<Paciente> ObterPacientePorId(string pacienteId, string terapeutaId)
        {
            try
            {
                var entity = await _database.BuscarEntidadeAsync<PacienteEntity>(nameof(PacienteEntity), pacienteId, terapeutaId);
                return _pacienteConverter.Convert(entity);
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterPacientePorId" },
                        { "Paciente", pacienteId },
                        { "Terapeuta", terapeutaId }
                    });
                throw new Exception("Erro ao obter paciente por id.", ex);
            }
        }

        public async Task<List<Paciente>> BuscarListaPacientesPorListaDeIds(List<string> pacienteIds)
        {
            if ( pacienteIds == null )
            {
                return null;
            }

            try
            {
                var listaEntities = new List<PacienteEntity>();
                foreach ( var pId in pacienteIds )
                {
                    var filtro = (Expression<Func<PacienteEntity, bool>>) ( p => p.PartitionKey == pId );
                    var resultado = await _database.BuscarTodasEntidadesAsync(nameof(PacienteEntity), filtro);
                    listaEntities.AddRange(resultado);
                }
                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }
                var pacientes = new List<Paciente>();
                listaEntities.ForEach(pac => pacientes.Add(_pacienteConverter.Convert(pac)));

                return pacientes;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarListaPacientesPorListaDeIds" }
                    });
                throw new Exception("Erro ao obter pacientes por ids.", ex);
            }
        }

        public async Task<bool> ValidarNomeUsuarioAsync(string nomeUsuario)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<PacienteEntity>(
                    nameof(PacienteEntity),
                    pac => pac.NomeUsuario == nomeUsuario && pac.Ativo == true);
                
                return listaEntities != null && listaEntities.Count > 0;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ValidarNomeUsuarioAsync" },
                        { "NomeUsuario", nomeUsuario }
                    });
                throw new Exception("Erro ao validar nome de usuário.", ex);
            }
        }

        public async Task<Paciente> BuscarPacientePorNomeUsuario(string nomeUsuario)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<PacienteEntity>(
                    nameof(PacienteEntity),
                    pac => pac.NomeUsuario == nomeUsuario && pac.Ativo == true);

                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }

                return _pacienteConverter.Convert(listaEntities[0]);
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarPacientePorNomeUsuario" },
                        { "NomeUsuario", nomeUsuario }
                    });
                throw new Exception("Erro ao buscar paciente por nome de usuário.", ex);
            }
        }

        public async Task<List<string>> ObterIdsCuidadoresPorIdPaciente(string pacienteId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<CuidadorPacienteEntity>(
                    nameof(CuidadorPacienteEntity),
                    cp => cp.RowKey == pacienteId);

                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }

                return listaEntities.Select(e => e.PartitionKey).ToList();
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterIdsCuidadoresPorIdPaciente" },
                        { "IdPaciente", pacienteId }
                    });
                throw new Exception("Erro ao obter cuidadores por id do paciente.", ex);
            }
        }

        public async Task<bool> AdicionarCuidadorAPacienteAsync(string cuidadorId, string pacienteId)
        {
            try
            {
                var relacionamentoExistente = await _database.BuscarTodasEntidadesAsync<CuidadorPacienteEntity>(
                    nameof(CuidadorPacienteEntity),
                    cp => cp.PartitionKey == cuidadorId && cp.RowKey == pacienteId);

                if (relacionamentoExistente != null && relacionamentoExistente.Count > 0)
                {
                    return false;
                }

                var cuidadorPacienteEntity = new CuidadorPacienteEntity
                {
                    PartitionKey = cuidadorId,
                    RowKey = pacienteId,
                    DataCriacao = DateTime.UtcNow
                };

                await _database.InserirEntidadeAsync(nameof(CuidadorPacienteEntity), cuidadorPacienteEntity);
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AdicionarCuidadorAPacienteAsync" },
                        { "CuidadorId", cuidadorId },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao adicionar cuidador ao paciente.", ex);
            }
        }

        public async Task<bool> RemoverCuidadorDePacienteAsync(string cuidadorId, string pacienteId)
        {
            try
            {
                var relacionamentoExistente = await _database.BuscarTodasEntidadesAsync<CuidadorPacienteEntity>(
                    nameof(CuidadorPacienteEntity),
                    cp => cp.PartitionKey == cuidadorId && cp.RowKey == pacienteId);

                if (relacionamentoExistente == null || relacionamentoExistente.Count == 0)
                {
                    return false;
                }

                var entidadeParaDeletar = relacionamentoExistente.First();
                await _database.DeletarEntidadeAsync(nameof(CuidadorPacienteEntity), entidadeParaDeletar);
                
                return true;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "RemoverCuidadorDePacienteAsync" },
                        { "CuidadorId", cuidadorId },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao remover cuidador do paciente.", ex);
            }
        }

        public async Task<List<NivelDificuldade>> ObterNiveisDificuldadePorPacienteAsync(string pacienteId)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<NivelDificuldadeEntity>(
                    nameof(NivelDificuldadeEntity),
                    nd => nd.PartitionKey == pacienteId);

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return null;
                }

                var niveisConverter = new NivelDificuldadeEntityConverter();
                var niveis = new List<NivelDificuldade>();
                listaEntities.ForEach(nd => niveis.Add(niveisConverter.Convert(nd)));

                return niveis;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "ObterNiveisDificuldadePorPacienteAsync" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao obter níveis de dificuldade por paciente.", ex);
            }
        }

        public async Task<NivelDificuldade> CriarOuAtualizarNivelDificuldadeAsync(NivelDificuldade nivelDificuldade)
        {
            try
            {
                var niveisConverter = new NivelDificuldadeEntityConverter();
                await _database.InserirOuAtualizarEntidadeAsync(nameof(NivelDificuldadeEntity), niveisConverter.Convert(nivelDificuldade));
                return nivelDificuldade;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarNivelDificuldadeAsync" },
                        { "PacienteId", nivelDificuldade.PacienteId },
                        { "CategoriaId", nivelDificuldade.CategoriaId }
                    });
                throw new Exception("Erro ao criar nível de dificuldade.", ex);
            }
        }

        public async Task<bool> DeletarNivelDificuldadeAsync(string pacienteId, string categoriaId)
        {
            try
            {
                await _database.DeletarEntidadeAsync(
                    nameof(NivelDificuldadeEntity),
                    new NivelDificuldadeEntity
                    {
                        PartitionKey = pacienteId,
                        RowKey = categoriaId
                    });
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarNivelDificuldadeAsync" },
                        { "PacienteId", pacienteId },
                        { "CategoriaId", categoriaId }
                    });
                throw new Exception("Erro ao deletar nível de dificuldade.", ex);
            }
        }

        public async Task<bool> DeletarTodasRelacoesCuidadorPacienteAsync(string pacienteId)
        {
            try
            {
                var relacionamentos = await _database.BuscarTodasEntidadesAsync<CuidadorPacienteEntity>(
                    nameof(CuidadorPacienteEntity),
                    cp => cp.RowKey == pacienteId);

                if (relacionamentos != null && relacionamentos.Count > 0)
                {
                    foreach (var relacionamento in relacionamentos)
                    {
                        await _database.DeletarEntidadeAsync(nameof(CuidadorPacienteEntity), relacionamento);
                    }
                }
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarTodasRelacoesCuidadorPacienteAsync" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao deletar relações cuidador/paciente.", ex);
            }
        }

        public async Task<bool> DeletarTodosNiveisDificuldadePorPacienteAsync(string pacienteId)
        {
            try
            {
                var niveis = await _database.BuscarTodasEntidadesAsync<NivelDificuldadeEntity>(
                    nameof(NivelDificuldadeEntity),
                    nd => nd.PartitionKey == pacienteId);

                if (niveis != null && niveis.Count > 0)
                {
                    foreach (var nivel in niveis)
                    {
                        await _database.DeletarEntidadeAsync(nameof(NivelDificuldadeEntity), nivel);
                    }
                }
                
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarTodosNiveisDificuldadePorPacienteAsync" },
                        { "PacienteId", pacienteId }
                    });
                throw new Exception("Erro ao deletar níveis de dificuldade do paciente.", ex);
            }
        }
    }
}
