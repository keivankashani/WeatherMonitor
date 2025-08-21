using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Application.Services;
using WeatherMonitor.ConsoleUI.Interfaces;
using WeatherMonitor.ConsoleUI.Services;

namespace WeatherMonitor.ConsoleUI;

public static class ConfigureServices
{
    public static IServiceCollection AddConsoelServices(this IServiceCollection services)
    {
        services.AddScoped<IConsoleService, ConsoleService>();

        return services;
    }
}
