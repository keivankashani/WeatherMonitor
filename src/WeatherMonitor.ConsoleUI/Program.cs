using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WeatherMonitor.Application;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Application.Common.Settings;
using WeatherMonitor.Application.Services;
using WeatherMonitor.ConsoleUI;
using WeatherMonitor.ConsoleUI.Interfaces;
using WeatherMonitor.ConsoleUI.Services;
using WeatherMonitor.Infrastructure;
using WeatherMonitor.Infrastructure.Services;

Console.WriteLine("Hello, World!");

var builder = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        config.SetBasePath(Directory.GetCurrentDirectory());
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        config.AddJsonFile($"appsettings.{hostingContext.HostingEnvironment.EnvironmentName}.json", optional: true, reloadOnChange: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureServices((hostContext, services) =>
    {
        services.Configure<AppConfigurationSettings>(
            hostContext.Configuration.GetSection(nameof(AppConfigurationSettings))
        );
        services.AddApplicationServices();
        services.AddInfrastructureServices();
        services.AddConsoelServices();
    });



var host = builder.Build();
var consoleService = host.Services.GetRequiredService<IConsoleService>();

await consoleService.RunAsync(args);