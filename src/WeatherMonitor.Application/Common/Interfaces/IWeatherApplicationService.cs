using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.DTOs;

namespace WeatherMonitor.Application.Common.Interfaces;

public interface IWeatherApplicationService
{
    Task<IEnumerable<WeatherObservationDto>> GetWeatherDataAsync(string wmo);
    Task<AverageTemperatureDto> GetAverageTemperatureAsync(string wmo, int hours = 72);
    Task<WeatherObservationDto?> GetLatestWeatherDataAsync(string wmo);
    Task<double?> GetSpecificWeatherDataAsync(string wmo, string dataType);
    Task<AverageTemperatureDto> GetAverageTemperatureByStationNameAsync(string stationName, int hours = 72);
}
