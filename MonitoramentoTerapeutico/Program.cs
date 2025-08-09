using Autofac.Extensions.DependencyInjection;
using Azure.Identity;
using MonitoramentoTerapeutico;
using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

var keyVaultName = builder.Configuration["KeyVaultName"];
var keyVaultUri = new Uri($"https://{keyVaultName}.vault.azure.net/");
builder.Configuration.AddAzureKeyVault(keyVaultUri, new DefaultAzureCredential());

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

var startup = new Startup(builder.Configuration);
startup.ConfigureServices(builder.Services);

builder.Host.ConfigureContainer<Autofac.ContainerBuilder>(startup.ConfigureContainer);

var app = builder.Build();

startup.Configure(app, app.Environment);

app.Run();
