using Autofac;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MonitoramentoTerapeutico.Application;
using MonitoramentoTerapeutico.Providers;
using MonitoramentoTerapeutico.Shared;
using MonitoramentoTerapeutico.Shared.Interfaces;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static MonitoramentoTerapeutico.Shared.AppConstants;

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
            services.AddAutoMapper(cfg => { }, typeof(ApplicationProfile));
            
            services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", builder =>
                {
                    builder.WithOrigins(_configuracaoAplicacao.FrontEndUrl)
                           .AllowAnyHeader()
                           .AllowAnyMethod();
                });
            });

            services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    // Customizar comportamento do modelo para garantir JSON correto
                })
                .AddMvcOptions(options =>
                {
                    // Registrar o custom model binder para DateTime
                    options.ModelBinderProviders.Insert(0, new DateTimeModelBinderProvider());
                })
                .AddJsonOptions(options =>
                {
                    // Usar camelCase para propriedades JSON (compatível com JavaScript/TypeScript)
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
                });
            
            services.AddEndpointsApiExplorer();
            
            // Configuração do Swagger com suporte a JWT
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo 
                { 
                    Title = "Monitoramento Terapêutico API", 
                    Version = "v1"
                });

                // Configuração do esquema de segurança JWT
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "\"Bearer <seu-token>\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                // Aplicar a autenticação JWT para todos os endpoints
                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,
                        },
                        new List<string>()
                    }
                });
            });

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

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = _configuracaoAplicacao.BackEndUrl,
                        ValidAudience = AudienceToken.GenericAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(_configuracaoAplicacao.JwtKey))
                    };
                    options.MapInboundClaims = false;
                });

            services.AddAuthorizationBuilder()
                .AddPolicy(Policies.UsuarioSitePolicy, policy =>
                    policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario))
                .AddPolicy(Policies.ClienteApiPolicy, policy =>
                    policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Cliente))
                .AddPolicy(Policies.AdministradorPolicy, policy =>
                    policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)
                            .RequireClaim(ClaimTypes.Role, TipoUsuario.Administrador))
                .AddPolicy(Policies.TerapeutaPolicy, policy =>
                    policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)
                            .RequireClaim(ClaimTypes.Role, TipoUsuario.Terapeuta, TipoUsuario.Administrador))
                .AddPolicy(Policies.ProfissionalTerapeuticoPolicy, policy =>
                    policy.RequireClaim(GruposToken.GrupoClaimName, GruposToken.Usuario)
                            .RequireClaim(ClaimTypes.Role, TipoUsuario.Assistente, TipoUsuario.Terapeuta, TipoUsuario.Administrador, TipoUsuario.Cuidador)); 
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
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Monitoramento Terapêutico API V1");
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
