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

        public string FrontEndUrl => "https://brave-sky-09a54690f.1.azurestaticapps.net/";
        public string AppInsightsConnectionString => GetValueFromConfig<string>("AppInsightsConnectionString");
    }
}
