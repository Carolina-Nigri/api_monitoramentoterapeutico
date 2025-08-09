using MonitoramentoTerapeutico.Shared.Interfaces;

namespace MonitoramentoTerapeutico
{
    public class ApplicationSettings : IApplicationSettings
    {
        private readonly IConfiguration _configProvider;
        private readonly IConfigurationSection _configApp;

        public ApplicationSettings(IConfiguration configProvider)
        {
            _configApp = configProvider.GetSection("AppConfiguration");
            _configProvider = configProvider;
        }

        private TType GetValueFromConfig<TType>(string key)
        {
            return _configProvider
                .GetSection("AppConfiguration")
                .GetValue<TType>(key);
        }

        public string FrontEndUrl => _configApp.GetValue<string>("FrontEndUrl");
        public string AppInsightsConnectionString => GetValueFromConfig<string>("AppInsightsConnectionString");
    }
}
