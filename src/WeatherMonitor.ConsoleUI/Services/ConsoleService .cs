using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.ConsoleUI.Interfaces;
using WeatherMonitor.Domain.Common.Extension;

namespace WeatherMonitor.ConsoleUI.Services;

public class ConsoleService : IConsoleService
{
    private readonly IWeatherApplicationService _weatherService;

    public ConsoleService(IWeatherApplicationService weatherService)
    {
        _weatherService = weatherService;
    }

    public async Task RunAsync(string[] args)
    {
        Console.WriteLine("=== Weather Monitor Console Application ===");
        Console.WriteLine("-------------------------------------------");

        try
        {
            string wmo = GetWeatherStationWmo(args);

            var station = WeatherStations.GetStationByWMO(wmo);

            if (station == null)
            {
                Console.WriteLine($"Warning: WMO {wmo} not found in predefined stations. Attempting to retrieve data anyway...");
            }

            Console.WriteLine($"Retrieving weather data for station: {station?.Name ?? "Unknown"} (WMO: {wmo})");
            Console.WriteLine("Calculating average temperature for the previous 72 hours...");
            Console.WriteLine();

            var averageTempData = await _weatherService.GetAverageTemperatureAsync(wmo, 72);

            Console.WriteLine("=== WEATHER OBSERVATION RESULTS ===");
            Console.WriteLine($"Station Name: {averageTempData.StationName}");
            Console.WriteLine($"WMO Code: {averageTempData.WMO}");
            Console.WriteLine($"Average Temperature (72 hours): {averageTempData.AverageTemperature:F1}°C");
            Console.WriteLine($"Calculated At: {averageTempData.CalculatedAt:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine();

            await DisplayLatestObservation(wmo);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine();
            Console.WriteLine("This might occur if:");
            Console.WriteLine("- The weather station WMO code is invalid");
            Console.WriteLine("- The Bureau of Meteorology service is unavailable");
            Console.WriteLine("- There is no data available for the specified time period");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }

    private string GetWeatherStationWmo(string[] args)
    {
        if (args.Length == 0)
        {
            var defaultStation = WeatherStations.GetDefaultStation();

            Console.WriteLine($"No station specified. Using default: {defaultStation.Name} (WMO: {defaultStation.WMO})");

            return defaultStation.WMO;
        }

        var input = args[0];

        if (WeatherStations.GetStationByWMO(input) != null)
        {
            return input;
        }

        var stationByName = WeatherStations.GetStationByName(input);

        if (stationByName != null)
        {
            Console.WriteLine($"Found station by name: {stationByName.Name} (WMO: {stationByName.WMO})");

            return stationByName.WMO;
        }

        Console.WriteLine($"Station '{input}' not found in predefined list. Treating as WMO code.");

        return input;
    }

    private async Task DisplayLatestObservation(string wmo)
    {
        try
        {
            var latestData = await _weatherService.GetLatestWeatherDataAsync(wmo);

            if (latestData != null)
            {
                Console.WriteLine("=== LATEST OBSERVATION DETAILS ===");
                Console.WriteLine($"Observation Time: {latestData.LocalDateTime:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine($"Current Temperature: {latestData.Temperature:F1}°C");
                Console.WriteLine($"Apparent Temperature: {latestData.ApparentTemperature:F1}°C");
                Console.WriteLine($"Humidity: {latestData.Humidity}%");
                Console.WriteLine($"Pressure: {latestData.Pressure:F1} hPa");
                Console.WriteLine($"Wind: {latestData.WindDirection} {latestData.WindSpeed} km/h");

                if (!string.IsNullOrEmpty(latestData.Weather))
                {
                    Console.WriteLine($"Conditions: {latestData.Weather}");
                }

                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not retrieve latest observation details: {ex.Message}");
            Console.WriteLine();
        }
    }
}
