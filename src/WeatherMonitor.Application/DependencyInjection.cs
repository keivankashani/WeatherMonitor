using MediatR.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Application.Services;

namespace WeatherMonitor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IWeatherApplicationService, WeatherApplicationService>();
        services.AddScoped<IWeatherService, WeatherService>();

        return services;
    }
}
