using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.DTOs;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Application.Common.Mapping;
using WeatherMonitor.Application.Common.Settings;
using WeatherMonitor.Domain.Common.Extension;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Application.Services;

public class WeatherApplicationService : IWeatherApplicationService
{
    private readonly IWeatherService _weatherService;
    private readonly int _bomApiHour;

    public WeatherApplicationService(IWeatherService weatherService , IOptions<AppConfigurationSettings> appConfigurationSettings)
    {
        _weatherService = weatherService;

        var options = appConfigurationSettings?.Value ?? throw new ArgumentNullException(nameof(appConfigurationSettings));

        if (options.WeatherApiSettings.Hour == 0)
        {
            throw new ArgumentException("BomWeather:Hour configuration is missing", nameof(appConfigurationSettings));
        }

        _bomApiHour = options.WeatherApiSettings.Hour;
    }

    public async Task<IEnumerable<WeatherObservationDto>> GetWeatherDataAsync(string wmo)
    {
        var observations = await _weatherService.GetWeatherDataAsync(wmo);

        if (observations == null || !observations.Any())
        {
            return Enumerable.Empty<WeatherObservationDto>();
        }

        return observations.Select(Mappings.WeatherObservationMapToDto);
    }

    public async Task<AverageTemperatureDto> GetAverageTemperatureAsync(string wmo, int hours = 72)
    {
        var station = WeatherStations.GetStationByWMO(wmo) ?? new WeatherStation { Name = "Unknown", WMO = wmo };

        if (string.IsNullOrWhiteSpace(wmo) || !WeatherStations.Stations.ContainsKey(wmo))
        {
            throw new ArgumentException($"Weather station with WMO '{wmo}' not found");
        }

        var averageTemp = await _weatherService.GetAverageTemperatureAsync(wmo, hours);

        return new AverageTemperatureDto
        {
            StationName = station.Name,
            WMO = wmo,
            AverageTemperature = Math.Round(averageTemp, 1),
            HoursCalculated = hours
        };
    }

    public async Task<AverageTemperatureDto> GetAverageTemperatureByStationNameAsync(string stationName, int hours = 72)
    {
        var station = WeatherStations.GetStationByName(stationName);

        if (station == null)
        {
            throw new ArgumentException($"Weather station '{stationName}' not found");
        }

        return await GetAverageTemperatureAsync(station.WMO, hours);
    }

    public async Task<WeatherObservationDto?> GetLatestWeatherDataAsync(string wmo)
    {
        var observation = await _weatherService.GetLatestWeatherDataAsync(wmo);

        return observation != null ? Mappings.WeatherObservationMapToDto(observation) : null;
    }

    public async Task<double?> GetSpecificWeatherDataAsync(string wmo, string dataType)
    {
        return await _weatherService.GetSpecificWeatherDataAsync(wmo, dataType);
    }
}
