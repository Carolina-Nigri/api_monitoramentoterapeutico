using AutoMapper;
using MonitoramentoTerapeutico.Application.DTOs;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Shared.Utilities;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using static MonitoramentoTerapeutico.Shared.AppConstants;

namespace MonitoramentoTerapeutico.Application
{
    public class OrganizacaoClienteAppService(
        IOrganizacaoClienteService organizacaoClienteService,
        IUsuariosAppService usuariosAppService,
        IMapper mapper)
        : IOrganizacaoClienteAppService
    {
        private readonly IOrganizacaoClienteService _organizacaoClienteService = organizacaoClienteService;
        private readonly IUsuariosAppService _usuariosAppService = usuariosAppService;
        private readonly IMapper _mapper = mapper;

        public async Task<OrganizacaoCliente> CriarOrganizacaoClienteAsync(OrganizacaoClienteDto request)
        {
            var organizacao = _mapper.Map<OrganizacaoCliente>(request);
            var retorno = await _organizacaoClienteService.AdicionarOrganizacaoClienteAsync(organizacao);

            if(!retorno) return null;

            return new OrganizacaoCliente
            {
                Id = organizacao.Id,
                Nome = organizacao.Nome,
                ClientId = organizacao.ClientId,
                AdministradorPrincipalId = organizacao.AdministradorPrincipalId,
                Ativo = true,
                DataCriacao = organizacao.DataCriacao
            };
        }

        public async Task<OrganizacaoCliente> CriarOrganizacaoComAdministradorAsync(CriarOrganizacaoComAdministradorDto request)
        {
            var nomeUsuarioExiste = await _usuariosAppService.ValidarNomeUsuario(request.NomeUsuarioAdministrador);
            if (nomeUsuarioExiste)
                throw new InvalidOperationException("Nome de usuário já existe.");

            string clientId;
            if (!string.IsNullOrWhiteSpace(request.ClientId))
            {
                var clientIdDisponivel = await _organizacaoClienteService.ValidarClientIdDisponivelAsync(request.ClientId);
                if (!clientIdDisponivel)
                    throw new InvalidOperationException("ClientId já está em uso. Escolha outro.");

                clientId = request.ClientId.ToUpper();
            }
            else
            {
                clientId = Guid.NewGuid().ToString();
            }

            var usuarioAdmin = new UsuarioDto
            {
                Id = request.CpfAdministrador,
                Nome = request.NomeAdministrador,
                NomeUsuario = request.NomeUsuarioAdministrador,
                Email = request.EmailAdministrador,
                Telefone = request.TelefoneAdministrador,
                Senha = request.SenhaAdministrador,
                Tipo = TipoUsuario.Administrador,
            };

            var adminCriado = await _usuariosAppService.CriarUsuarioAsync(usuarioAdmin, null);
            if (adminCriado == null)
                throw new InvalidOperationException("Erro ao criar usuário administrador.");

            try
            {
                var organizacaoDto = new OrganizacaoClienteDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Nome = request.NomeOrganizacao,
                    ClientId = clientId,
                    AdministradorPrincipalId = adminCriado.Id,
                    DataCriacao = DateTime.UtcNow,
                    Ativo = true
                };

                var organizacao = await CriarOrganizacaoClienteAsync(organizacaoDto);
                if (organizacao == null)
                {
                    await _usuariosAppService.DeletarUsuarioAsync(adminCriado.Id);
                    throw new InvalidOperationException("Erro ao criar organização.");
                }

                adminCriado.OrganizacaoId = organizacao.Id;
                await _usuariosAppService.AtualizarUsuarioAsync(adminCriado);

                return organizacao;
            }
            catch
            {
                await _usuariosAppService.DeletarUsuarioAsync(adminCriado.Id);
                throw;
            }
        }

        public async Task<OrganizacaoClienteDto> ObterOrganizacaoClientePorIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            var organizacao = await _organizacaoClienteService.BuscarOrganizacaoPorIdAsync(id);

            if (organizacao == null)
                return null;

            return _mapper.Map<OrganizacaoClienteDto>(organizacao);
        }

        public async Task<OrganizacaoClienteDto> AtualizarOrganizacaoClienteAsync(string id, OrganizacaoClienteDto dadosAtualizacao)
        {
            if (string.IsNullOrWhiteSpace(id) || dadosAtualizacao == null)
                return null;

            var sucesso = await _organizacaoClienteService.AtualizarOrganizacaoClienteAsync(_mapper.Map<OrganizacaoCliente>(dadosAtualizacao));
            if (!sucesso)
                return null;

            return dadosAtualizacao;
        }

        public async Task<bool> ValidarClientIdAsync(string clientId)
        {
            clientId = clientId.ToUpper();
            return await _organizacaoClienteService.ValidarClientIdDisponivelAsync(clientId);
        }

        public async Task<string> GerarNovoClientSecretAsync(string idOrganizacao)
        {
            return await _organizacaoClienteService.GerarNovoClientSecretAsync(idOrganizacao);
        }
    }
}
