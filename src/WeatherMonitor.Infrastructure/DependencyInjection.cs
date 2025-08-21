using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Infrastructure.Services;

namespace WeatherMonitor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddHttpClient<IBomWeatherDataService, BomWeatherDataService>();

        services.AddScoped<IBomWeatherDataService, BomWeatherDataService>();

        return services;
    }
}
