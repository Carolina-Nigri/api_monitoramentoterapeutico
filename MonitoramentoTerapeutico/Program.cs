using Autofac.Extensions.DependencyInjection;
using MonitoramentoTerapeutico;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);

builder.Host.ConfigureContainer<Autofac.ContainerBuilder>(startup.ConfigureContainer);

var app = builder.Build();

startup.Configure(app, app.Environment);

app.Run();
