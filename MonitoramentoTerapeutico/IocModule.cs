using Autofac;
using Azure.Data.Tables;
using MonitoramentoTerapeutico.Application;
using MonitoramentoTerapeutico.Application.Interfaces;
using MonitoramentoTerapeutico.Domain;
using MonitoramentoTerapeutico.Domain.Interfaces;
using MonitoramentoTerapeutico.Domain.Interfaces.Repositores;
using MonitoramentoTerapeutico.Domain.Models;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Converters;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.Interfaces;
using MonitoramentoTerapeutico.Infra.DataPersistence.AzureTableStorage.TableEntities;
using MonitoramentoTerapeutico.Shared;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Diagnostics.CodeAnalysis;

namespace MonitoramentoTerapeutico
{
    [ExcludeFromCodeCoverage]
    public class IocModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            ConfigurarInjecoesApplicationLayer(builder);
            ConfigurarInjecoesDomainLayer(builder);
            ConfigurarInjecoesInfrastructureLayer(builder);
            ConfigurarInjecoesShared(builder);
            ConfigurarInjecoesUtils(builder);
        }

        private static void ConfigurarInjecoesApplicationLayer(ContainerBuilder builder)
        {
            builder.RegisterType<HabilidadesAppService>().As<IHabilidadesAppService>();
            builder.RegisterType<SessaoInterativaAppService>().As<ISessaoInterativaAppService>();
            builder.RegisterType<UsuariosAppService>().As<IUsuariosAppService>();
            builder.RegisterType<AuthAppService>().As<IAuthAppService>();
            builder.RegisterType<OrganizacaoClienteAppService>().As<IOrganizacaoClienteAppService>();
            builder.RegisterType<PacientesAppService>().As<IPacientesAppService>();

            // Converter
            //builder.RegisterType<RequestConverter>().As<IOneWayConverter<MeuRequest, Request>>();
        }

        private static void ConfigurarInjecoesDomainLayer(ContainerBuilder builder)
        {
            // Repositories
            builder.RegisterType<HabilidadesTableStorage>().As<IHabilidadesRepository>();
            builder.RegisterType<SessaoInterativaTableStorage>().As<ISessaoInterativaRepository>();
            builder.RegisterType<UsuariosTableStorage>().As<IUsuariosRepository>();
            builder.RegisterType<OrganizacaoClienteTableStorage>().As<IOrganizacaoClienteRepository>();
            builder.RegisterType<PacientesTableStorage>().As<IPacientesRepository>();

            // Services
            builder.RegisterType<HabilidadesService>().As<IHabilidadesService>();
            builder.RegisterType<SessaoInterativaService>().As<ISessaoInterativaService>();
            builder.RegisterType<UsuariosService>().As<IUsuariosService>();
            builder.RegisterType<AuthService>().As<IAuthService>();
            builder.RegisterType<OrganizacaoClienteService>().As<IOrganizacaoClienteService>();
            builder.RegisterType<PacientesService>().As<IPacientesService>();

            // Data Agents
            //builder.RegisterType<XXXXXAgent>().As<IXXXXXAgent>();
        }

        private static void ConfigurarInjecoesInfrastructureLayer(ContainerBuilder builder)
        {
            ConfigurarInjecoesDataAgents(builder);
            ConfigurarInjecoesDataPersistence(builder);
        }

        private static void ConfigurarInjecoesDataPersistence(ContainerBuilder builder)
        {
            builder.Register(c =>
            {
                var config = c.Resolve<IApplicationSettings>();

                return new TableServiceClient(
                    config.AzureTableStorageConnectionString);

            }).As<TableServiceClient>().SingleInstance();

            builder.RegisterType<AzureTableFactory>().As<IAzureTableFactory>();
            builder.RegisterType<AzureTableDatabase>().As<IAzureTableDatabase>();
            builder.RegisterType<HabilidadeEntityConverter>().As<ITwoWayConverter<HabilidadeEntity, Habilidade>>();
            builder.RegisterType<SessaoInterativaEntityConverter>().As<ITwoWayConverter<SessaoInterativaEntity, SessaoInterativa>>();
            builder.RegisterType<HabilidadeAvaliadaEntityConverter>().As<ITwoWayConverter<HabilidadeAvaliadaEntity, HabilidadeAvaliada>>();
            builder.RegisterType<UsuarioEntityConverter>().As<ITwoWayConverter<UsuarioEntity, Usuario>>();
            builder.RegisterType<OrganizacaoClienteEntityConverter>().As<ITwoWayConverter<OrganizacaoClienteEntity, OrganizacaoCliente>>();
            builder.RegisterType<PacienteEntityConverter>().As<ITwoWayConverter<PacienteEntity, Paciente>>();
        }

        private static void ConfigurarInjecoesDataAgents(ContainerBuilder builder)
        {
            //builder.Register(c =>
            //{
            //    var config = c.Resolve<IApplicationSettings>();
            //    var memoryCache = c.Resolve<IMemoryCache>();

            //    var options = new RestClientOptions(config.MinhaUrl);

            //    return new MeuTokenService(
            //        new RestClient(options),
            //        config,
            //        memoryCache
            //    );

            //}).As<IMeuTokenService>().SingleInstance();

            //builder.RegisterType<XXXService>().As<IXXXService>();
        }

        private static void ConfigurarInjecoesShared(ContainerBuilder builder)
        {
            builder.RegisterType<ApplicationInsightsLogger>().As<IApplicationLogger>().SingleInstance();
        }

        private static void ConfigurarInjecoesUtils(ContainerBuilder builder)
        {
            //builder.RegisterType<RandomUtils>().SingleInstance();
        }
    }
}
