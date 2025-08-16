namespace MonitoramentoTerapeutico.Shared.Interfaces
{
    public interface IApplicationSettings
    {
        string FrontEndUrl { get; }
        string BackEndUrl { get; }
        string AppInsightsConnectionString { get; }
        string AzureTableStorageConnectionString { get; }
        string JwtKey { get; }
    }
}
