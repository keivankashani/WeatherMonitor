using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Application.Common.Interfaces;

public interface IWeatherService
{
    Task<IEnumerable<WeatherObservation>> GetWeatherDataAsync(string wmo);
    Task<double> GetAverageTemperatureAsync(string wmo, int hours = 72);
    Task<WeatherObservation?> GetLatestWeatherDataAsync(string wmo);
    Task<double?> GetSpecificWeatherDataAsync(string wmo, string dataType);
}
