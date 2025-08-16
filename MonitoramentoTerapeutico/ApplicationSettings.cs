using Microsoft.Extensions.Configuration;
using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico
{
    public class ApplicationSettings : IApplicationSettings
    {
        private readonly IConfiguration _configProvider;

        public ApplicationSettings(IConfiguration configProvider)
        {
            _configProvider = configProvider;
        }

        private TType GetValueFromConfig<TType>(string key)
        {
            return _configProvider
                .GetSection("AppConfiguration")
                .GetValue<TType>(key);
        }

        public string FrontEndUrl => GetValueFromConfig<string>("FrontEndUrl");
        public string BackEndUrl => GetValueFromConfig<string>("BackEndUrl");
        public string AppInsightsConnectionString => GetValueFromConfig<string>("AppInsightsConnectionString");
        public string AzureTableStorageConnectionString => GetValueFromConfig<string>("AzureTableStorageConnectionString");
        public string JwtKey => GetValueFromConfig<string>("JwtKey");
    }
}
