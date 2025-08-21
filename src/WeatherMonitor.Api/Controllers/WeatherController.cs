using Microsoft.AspNetCore.Mvc;
using WeatherMonitor.Application.Common.Interfaces;
using WeatherMonitor.Domain.Common.Extension;

namespace WeatherMonitor.Api.Controllers;


[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherApplicationService _weatherService;
    private readonly ILogger<WeatherController> _logger;

    public WeatherController(IWeatherApplicationService weatherService, ILogger<WeatherController> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    [HttpGet("stations")]
    public IActionResult GetAvailableStations()
    {
        var stations = WeatherStations.Stations.Values.Select(s => new { s.Name, s.WMO });

        if (stations == null || !stations.Any())
        {
            return NotFound(new { error = "No weather stations available" });
        }

        return Ok(stations);
    }

    [HttpGet("station/{wmo}")]
    public async Task<IActionResult> GetWeatherData(string wmo)
    {
        try
        {
            var data = await _weatherService.GetWeatherDataAsync(wmo);

            if (data == null || !data.Any())
            {
                return NotFound(new { error = $"No weather data found for station {wmo}" });
            }

            return Ok(data);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error retrieving weather data for station {WMO}", wmo);

            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving weather data for station {WMO}", wmo);

            return StatusCode(500, new { error = "An unexpected error occurred" });
        }
    }

    [HttpGet("station/{wmo}/average-temperature")]
    public async Task<IActionResult> GetAverageTemperature(string wmo, [FromQuery] int hours = 72)
    {
        try
        {
            if (hours <= 0 || hours > 168) // Max 1 week
            {
                return BadRequest(new { error = "Hours must be between 1 and 168" });
            }

            var data = await _weatherService.GetAverageTemperatureAsync(wmo, hours);

            if (data == null)
            {
                return NotFound(new { error = $"No temperature data found for station {wmo} in the last {hours} hours" });
            }

            return Ok(data);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error calculating average temperature for station {WMO}", wmo);

            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error calculating average temperature for station {WMO}", wmo);

            return StatusCode(500, new { error = "An unexpected error occurred" });
        }
    }

    [HttpGet("station/{wmo}/latest")]
    public async Task<IActionResult> GetLatestWeatherData(string wmo)
    {
        try
        {
            var data = await _weatherService.GetLatestWeatherDataAsync(wmo);

            if (data == null)
            {
                return NotFound(new { error = $"No weather data found for station {wmo}" });
            }

            return Ok(data);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error retrieving latest weather data for station {WMO}", wmo);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving latest weather data for station {WMO}", wmo);
            return StatusCode(500, new { error = "An unexpected error occurred" });
        }
    }

    [HttpGet("station/{wmo}/data/{dataType}")]
    public async Task<IActionResult> GetSpecificWeatherData(string wmo, string dataType)
    {
        try
        {
            var data = await _weatherService.GetSpecificWeatherDataAsync(wmo, dataType);

            if (data == null)
            {
                return NotFound(new { error = $"No {dataType} data found for station {wmo}" });
            }

            return Ok(new
            {
                wmo = wmo,
                dataType = dataType,
                data = data,
                retrievedAt = DateTime.Now
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error retrieving {DataType} data for station {WMO}", dataType, wmo);

            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error retrieving {DataType} data for station {WMO}", dataType, wmo);

            return StatusCode(500, new { error = "An unexpected error occurred" });
        }
    }
}
