using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Application.Common.Mapping;
using WeatherMonitor.Application.Common.Models;
using WeatherMonitor.Application.Common.Settings;
using WeatherMonitor.Domain.Common.Extension;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Infrastructure.Services;

public class BomWeatherDataService : IBomWeatherDataService
{
    private readonly HttpClient _httpClient;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private readonly JsonSerializerOptions _jsonSerializerOptions;
    private readonly string _bomApiBaseUrl;
    private readonly string _bomApiUrlId;

    public BomWeatherDataService(IHttpClientFactory httpClientFactory, IOptions<AppConfigurationSettings> appConfigurationSettings , IConfiguration configuration)
    {
        _httpClient = httpClientFactory.CreateClient();
        _cancellationTokenSource = new CancellationTokenSource();

        _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var options = appConfigurationSettings?.Value ?? throw new ArgumentNullException(nameof(appConfigurationSettings));

        _bomApiBaseUrl = options.WeatherApiSettings.BaseUrl ?? throw new ArgumentNullException("AppConfigurationSettings:WeatherApiSettings:BaseUrl configuration is missing", nameof(appConfigurationSettings));
        _bomApiUrlId = options.WeatherApiSettings.UrlId ?? throw new ArgumentNullException("AppConfigurationSettings:WeatherApiSettings:UrlId configuration is missing", nameof(appConfigurationSettings));

        if (string.IsNullOrWhiteSpace(options.WeatherApiSettings.BaseUrl))
        {
            options.WeatherApiSettings.BaseUrl = "http://www.bom.gov.au/fwo/";
        }

        if (string.IsNullOrWhiteSpace(options.WeatherApiSettings.UrlId))
        {
            options.WeatherApiSettings.UrlId = "IDS60901";
        }

    }

    public async Task<IEnumerable<WeatherObservation>> GetWeatherObservationsAsync(string wmo)
    {
        var url = $"{_bomApiBaseUrl}{_bomApiUrlId}/{_bomApiUrlId}.{wmo}.json";

        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.0.0 Safari/537.36");
            request.Headers.Host = "www.bom.gov.au";
            request.Headers.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");

            var response = await _httpClient.SendAsync(request, _cancellationTokenSource.Token);

            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var bomData = JsonSerializer.Deserialize<BomWeatherData>(jsonContent, _jsonSerializerOptions);

            if (bomData?.Observations?.Data == null)
            {
                return Enumerable.Empty<WeatherObservation>();
            }

            var stationName = bomData.Observations.Header?.FirstOrDefault()?.Name ??
                            WeatherStations.GetStationByWMO(wmo)?.Name ?? "Unknown Station";

            return bomData.Observations.Data
                .Where(d => d != null)
                .Select(d => Mappings.MapToWeatherObservation(d, stationName, wmo))
                .Where(w => w != null)
                .OrderByDescending(w => w.LocalDateTime)
                .ToList();
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException($"Failed to retrieve weather data for station {wmo}: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"Failed to parse weather data for station {wmo}: {ex.Message}", ex);
        }
    }

    public async Task<WeatherObservation?> GetLatestWeatherObservationAsync(string wmo)
    {
        var observations = await GetWeatherObservationsAsync(wmo);

        if (observations == null || !observations.Any())
        {
            return null;
        }

        return observations.FirstOrDefault();
    }

    public async Task<double?> GetSpecificWeatherDataAsync(string wmo, string dataType)
    {
        var latest = await GetLatestWeatherObservationAsync(wmo);
        if (latest == null) return null;

        return dataType.ToLowerInvariant() switch
        {
            "temperature" or "temp" => latest.Temperature,
            "apparenttemperature" or "apparent_temp" or "app_temp" => latest.ApparentTemperature,
            "dewpoint" or "dew_point" => latest.DewPoint,
            "humidity" => latest.Humidity,
            "pressure" => latest.Pressure,
            "windspeed" or "wind_speed" => latest.WindSpeed,
            _ => null
        };
    }
}
