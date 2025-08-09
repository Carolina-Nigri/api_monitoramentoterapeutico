using Autofac;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using MonitoramentoTerapeutico.Shared.Interfaces;
using MonitoramentoTerapeutico.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace MonitoramentoTerapeutico
{
    public class Startup
    {
        public IConfiguration Configuration { get; }
        private readonly ApplicationSettings _configuracaoAplicacao;

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            _configuracaoAplicacao = new ApplicationSettings(Configuration);
        }

        // Aqui é onde você adiciona os serviços padrão do ASP.NET
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IApplicationSettings>(_configuracaoAplicacao);

            services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", builder =>
                {
                    builder.WithOrigins(_configuracaoAplicacao.FrontEndUrl)
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                });
            });

            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddSingleton<IApplicationLogger, ApplicationInsightsLogger>();
            services.AddSingleton(_ =>
            {
                var config = new TelemetryConfiguration
                {
                    ConnectionString = _configuracaoAplicacao.AppInsightsConnectionString
                };

                return new TelemetryClient(config);
            });
            services.AddApplicationInsightsTelemetry(options =>
                options.ConnectionString = _configuracaoAplicacao.AppInsightsConnectionString);

            // Exemplo de Auth, CORS, etc.
            services.AddAuthentication();
            services.AddAuthorization();
        }

        // Aqui você configura o container do Autofac
        public void ConfigureContainer(ContainerBuilder builder)
        {
            builder.RegisterModule(new IocModule());
        }

        // Configuração do pipeline HTTP
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if ( env.IsDevelopment() )
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
                    c.RoutePrefix = string.Empty;
                });
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseCors("AllowReactApp");

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
