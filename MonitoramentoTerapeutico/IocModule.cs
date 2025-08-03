using Autofac;
using MonitoramentoTerapeutico.Shared.Interfaces;
using MonitoramentoTerapeutico.Shared;

namespace MonitoramentoTerapeutico
{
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
            //builder.RegisterType<XXXAppService>().As<IXXXAppService>();
            
            // Converter
            //builder.RegisterType<RequestConverter>().As<IOneWayConverter<MeuRequest, Request>>();
        }

        private static void ConfigurarInjecoesDomainLayer(ContainerBuilder builder)
        {
            // Repositories
            //builder.RegisterType<MinhaTabelaAzureTable>().As<IMinhaTabelaRepository>();

            // Services
            //builder.RegisterType<MeuServiceService>().As<IMeuServiceService>();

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
            //builder.Register(c =>
            //{
            //    var config = c.Resolve<IApplicationSettings>();

            //    return new TableServiceClient(
            //        config.AzureTableStorageConnectionString);

            //}).As<TableServiceClient>().SingleInstance();


            //builder.RegisterType<AzureTableFactory>().As<IAzureTableFactory>();
            //builder.RegisterType<AzureTableDatabase>().As<IAzureTableDatabase>();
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
