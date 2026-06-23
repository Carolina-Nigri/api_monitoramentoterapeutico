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
            ConfigurarInjecoesDataPersistence(builder);
            ConfigurarInjecoesShared(builder);
        }

        private static void ConfigurarInjecoesApplicationLayer(ContainerBuilder builder)
        {
            builder.RegisterType<ProtocoloIntervencaoAppService>().As<IProtocoloIntervencaoAppService>();
            builder.RegisterType<CategoriaAppService>().As<ICategoriaAppService>();
            builder.RegisterType<HabilidadesAppService>().As<IHabilidadesAppService>();
            builder.RegisterType<SessaoInterativaAppService>().As<ISessaoInterativaAppService>();
            builder.RegisterType<UsuariosAppService>().As<IUsuariosAppService>();
            builder.RegisterType<AuthAppService>().As<IAuthAppService>();
            builder.RegisterType<OrganizacaoClienteAppService>().As<IOrganizacaoClienteAppService>();
            builder.RegisterType<PacientesAppService>().As<IPacientesAppService>();
            builder.RegisterType<MetasTerapeuticasAppService>().As<IMetasTerapeuticasAppService>();
            builder.RegisterType<MetricasDesempenhoAppService>().As<IMetricasDesempenhoAppService>();
            builder.RegisterType<ObservacaoFamiliarAppService>().As<IObservacaoFamiliarAppService>();
        }

        private static void ConfigurarInjecoesDomainLayer(ContainerBuilder builder)
        {
            // Repositories
            builder.RegisterType<ProtocoloIntervencaoTableStorage>().As<IProtocoloIntervencaoRepository>();
            builder.RegisterType<CategoriaTableStorage>().As<ICategoriaRepository>();
            builder.RegisterType<HabilidadesTableStorage>().As<IHabilidadesRepository>();
            builder.RegisterType<SessaoInterativaTableStorage>().As<ISessaoInterativaRepository>();
            builder.RegisterType<UsuariosTableStorage>().As<IUsuariosRepository>();
            builder.RegisterType<OrganizacaoClienteTableStorage>().As<IOrganizacaoClienteRepository>();
            builder.RegisterType<PacientesTableStorage>().As<IPacientesRepository>();
            builder.RegisterType<MetasTerapeuticasTableStorage>().As<IMetasTerapeuticasRepository>();
            builder.RegisterType<MetricasDesempenhoTableStorage>().As<IMetricasDesempenhoRepository>();
            builder.RegisterType<ObservacaoFamiliarTableStorage>().As<IObservacaoFamiliarRepository>();

            // Services
            builder.RegisterType<ProtocoloIntervencaoService>().As<IProtocoloIntervencaoService>();
            builder.RegisterType<CategoriaService>().As<ICategoriaService>();
            builder.RegisterType<HabilidadesService>().As<IHabilidadesService>();
            builder.RegisterType<SessaoInterativaService>().As<ISessaoInterativaService>();
            builder.RegisterType<UsuariosService>().As<IUsuariosService>();
            builder.RegisterType<AuthService>().As<IAuthService>();
            builder.RegisterType<OrganizacaoClienteService>().As<IOrganizacaoClienteService>();
            builder.RegisterType<PacientesService>().As<IPacientesService>();
            builder.RegisterType<MetasTerapeuticasService>().As<IMetasTerapeuticasService>();
            builder.RegisterType<MetricasDesempenhoService>().As<IMetricasDesempenhoService>();
            builder.RegisterType<ObservacaoFamiliarService>().As<IObservacaoFamiliarService>();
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
            
            builder.RegisterType<ProtocoloIntervencaoEntityConverter>().As<ITwoWayConverter<ProtocoloIntervencaoEntity, ProtocoloIntervencao>>();
            builder.RegisterType<CategoriaEntityConverter>().As<ITwoWayConverter<CategoriaEntity, Categoria>>();
            builder.RegisterType<HabilidadeEntityConverter>().As<ITwoWayConverter<HabilidadeEntity, Habilidade>>();
            builder.RegisterType<SessaoInterativaEntityConverter>().As<ITwoWayConverter<SessaoInterativaEntity, SessaoInterativa>>();
            builder.RegisterType<HabilidadeAvaliadaEntityConverter>().As<ITwoWayConverter<HabilidadeAvaliadaEntity, HabilidadeAvaliada>>();
            builder.RegisterType<UsuarioEntityConverter>().As<ITwoWayConverter<UsuarioEntity, Usuario>>();
            builder.RegisterType<OrganizacaoClienteEntityConverter>().As<ITwoWayConverter<OrganizacaoClienteEntity, OrganizacaoCliente>>();
            builder.RegisterType<PacienteEntityConverter>().As<ITwoWayConverter<PacienteEntity, Paciente>>();
            builder.RegisterType<MetaTerapeuticaEntityConverter>().As<ITwoWayConverter<MetaTerapeuticaEntity, MetaTerapeutica>>();
            builder.RegisterType<MetricaDesempenhoEntityConverter>().As<ITwoWayConverter<MetricaDesempenhoEntity, MetricaDesempenho>>();
            builder.RegisterType<ObservacaoFamiliarEntityConverter>().As<ITwoWayConverter<ObservacaoFamiliarEntity, ObservacaoFamiliar>>();
        }

        private static void ConfigurarInjecoesShared(ContainerBuilder builder)
        {
            builder.RegisterType<ApplicationInsightsLogger>().As<IApplicationLogger>().SingleInstance();
        }
    }
}
