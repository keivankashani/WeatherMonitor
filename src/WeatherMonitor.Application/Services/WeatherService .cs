using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.DTOs;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Application.Common.Settings;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Application.Services;

public class WeatherService : IWeatherService
{
    private readonly IBomWeatherDataService _bomWeatherDataService;
    private readonly int _bomApiHour;

    public WeatherService(IBomWeatherDataService bomWeatherDataService, IOptions<AppConfigurationSettings> appConfigurationSettings)
    {
        _bomWeatherDataService = bomWeatherDataService;

        var options = appConfigurationSettings?.Value ?? throw new ArgumentNullException(nameof(appConfigurationSettings));

        if (options.WeatherApiSettings.Hour == 0)
        {
            throw new ArgumentException("BomWeather:Hour configuration is missing", nameof(appConfigurationSettings));
        }

        _bomApiHour = options.WeatherApiSettings.Hour;
    }

    public async Task<IEnumerable<WeatherObservation>> GetWeatherDataAsync(string wmo)
    {
        return await _bomWeatherDataService.GetWeatherObservationsAsync(wmo);
    }

    public async Task<double> GetAverageTemperatureAsync(string wmo, int hours = 72)
    {
        var observations = await _bomWeatherDataService.GetWeatherObservationsAsync(wmo);

        var cutoffTime = DateTime.Now.AddHours(-hours);
        var recentObservations = observations
                                 .Where(o => o.LocalDateTime >= cutoffTime && o.Temperature.HasValue)
                                 .ToList();

        if (!recentObservations.Any())
        {
            throw new InvalidOperationException($"No temperature data available for the last {hours} hours for station {wmo}");
        }

        return recentObservations.Average(o => o.Temperature!.Value);
    }

    public async Task<WeatherObservation?> GetLatestWeatherDataAsync(string wmo)
    {
        return await _bomWeatherDataService.GetLatestWeatherObservationAsync(wmo);

    }

    public async Task<double?> GetSpecificWeatherDataAsync(string wmo, string dataType)
    {
        return await _bomWeatherDataService.GetSpecificWeatherDataAsync(wmo, dataType);
    }
}
