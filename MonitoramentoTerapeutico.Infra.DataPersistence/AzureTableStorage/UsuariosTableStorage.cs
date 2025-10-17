using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage
{
    public class UsuariosTableStorage(
        IAzureTableDatabase database,
        IApplicationLogger logger,
        ITwoWayConverter<UsuarioEntity, Usuario> usuarioConverter) : IUsuariosRepository
    {
        private readonly IAzureTableDatabase _database = database;
        private readonly IApplicationLogger _logger = logger;
        private readonly ITwoWayConverter<UsuarioEntity, Usuario> _usuarioConverter = usuarioConverter;

        public async Task<List<Usuario>> BsucarListaCuidadoresPorTerapeuta(string idTerapeuta)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<UsuarioEntity>(
                    nameof(UsuarioEntity),
                    u => u.TerapeutaResponsavelId == idTerapeuta 
                    && u.Tipo == TipoUsuario.Cuidador 
                    && u.Ativo == true
                );

                if (listaEntities == null || listaEntities.Count == 0)
                {
                    return null;
                }
                var cuidadores = new List<Usuario>();
                listaEntities.ForEach(u => cuidadores.Add(_usuarioConverter.Convert(u)));
                return cuidadores;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BsucarListaCuidadoresPorTerapeuta" },
                        { "IdTerapeuta", idTerapeuta }
                    });
                throw new Exception("Erro ao buscar lista de cuidadores por terapeuta.", ex);
            }
        }

        public async Task<List<Usuario>> BuscarMembrosOrganizacaoPorTipoUsuario(string idOrganizacao, string tipoUsuario)
        {
            try
            {
                Expression<Func<UsuarioEntity, bool>> condicao = string.IsNullOrEmpty(tipoUsuario) ?
                    u => u.OrganizacaoId == idOrganizacao :
                    u => u.OrganizacaoId == idOrganizacao && u.Tipo == tipoUsuario;

                var listaEntities = await _database.BuscarTodasEntidadesAsync<UsuarioEntity>(
                    nameof(UsuarioEntity),
                    condicao
                );

                return listaEntities?.Select(u => _usuarioConverter.Convert(u)).ToList();
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarMembrosOrganizacaoPorTipoUsuario" },
                        { "IdOrganização", idOrganizacao },
                        { "TipoUsuario", tipoUsuario }
                    });
                throw new Exception("Erro ao buscar membros organização por tipo usuário.", ex);
            }
        }

        public async Task<Usuario> BuscarUsuarioPorNomeUsuario(string nomeUsuario)
        {
            try
            {
                var usuarioEntity = await _database.BuscarTodasEntidadesAsync<UsuarioEntity>(
                    nameof(UsuarioEntity),
                    u => u.RowKey == nomeUsuario
                );

                if (usuarioEntity == null || usuarioEntity.Count == 0)
                {
                    return null;
                }
                return _usuarioConverter.Convert(usuarioEntity.FirstOrDefault());
            }
            catch(Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarUsuarioPorNomeUsuario" },
                        { "NomeUsuario", nomeUsuario }
                    });
                throw new Exception("Erro ao buscar usuário por nome de usuário.", ex);
            }
        }

        public async Task<bool> CriarUsuarioAsync(Usuario usuario)
        {
            try
            {
                await _database.InserirEntidadeAsync(nameof(UsuarioEntity), _usuarioConverter.Convert(usuario));
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "CriarUsuarioAsync" },
                        { "Usuario", JsonSerializer.Serialize(usuario) }
                    });
                throw new Exception("Erro ao criar usuário.", ex);
            }
        }

        public async Task<bool> AtualizarUsuarioAsync(Usuario usuario)
        {
            try
            {
                await _database.AtualizarEntidadeAsync(nameof(UsuarioEntity), _usuarioConverter.Convert(usuario));
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "AtualizarUsuarioAsync" },
                        { "Usuario", JsonSerializer.Serialize(usuario) }
                    });
                throw new Exception("Erro ao atualizar usuário.", ex);
            }
        }

        public async Task<List<Usuario>> BuscarUsuariosPorListaDeIds(List<string> usuarioIds)
        {
            try
            {
                var listaEntities = new List<UsuarioEntity>();
                foreach ( var userId in usuarioIds )
                {
                    var filtro = (Expression<Func<UsuarioEntity, bool>>) ( u => u.PartitionKey == userId );
                    var resultado = await _database.BuscarTodasEntidadesAsync(nameof(UsuarioEntity), filtro);
                    listaEntities.AddRange(resultado);
                }
                
                if ( listaEntities == null || listaEntities.Count == 0 )
                {
                    return null;
                }
                
                var usuarios = new List<Usuario>();
                listaEntities.ForEach(u => usuarios.Add(_usuarioConverter.Convert(u)));

                return usuarios;
            }
            catch ( Exception ex )
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "BuscarUsuariosPorListaDeIds" }
                    });
                throw new Exception("Erro ao buscar usuários por lista de ids.", ex);
            }
        }

        public async Task<bool> ValidarNomeUsuarioAsync(string nomeUsuario)
        {
            try
            {
                var listaEntities = await _database.BuscarTodasEntidadesAsync<UsuarioEntity>(
                    nameof(UsuarioEntity),
                    usuario => usuario.RowKey == nomeUsuario && usuario.Ativo == true);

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

        public async Task<bool> DeletarUsuarioAsync(string idUsuario)
        {
            try
            {
                var usuarioEntity = await _database.BuscarTodasEntidadesAsync<UsuarioEntity>(
                    nameof(UsuarioEntity),
                    u => u.PartitionKey == idUsuario
                );

                if (usuarioEntity == null || usuarioEntity.Count == 0)
                {
                    return false;
                }

                await _database.DeletarEntidadeAsync(nameof(UsuarioEntity), usuarioEntity.FirstOrDefault());
                return true;
            }
            catch (Exception ex)
            {
                _logger.RegistrarException(
                    ex,
                    new Dictionary<string, string> {
                        { "Método", "DeletarUsuarioAsync" },
                        { "IdUsuario", idUsuario }
                    });
                throw new Exception("Erro ao deletar usuário.", ex);
            }
        }
    }
}
