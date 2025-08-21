using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Application.Common.Interfaces;

public interface IBomWeatherDataService
{
    Task<IEnumerable<WeatherObservation>> GetWeatherObservationsAsync(string wmo);
    Task<WeatherObservation?> GetLatestWeatherObservationAsync(string wmo);
    Task<double?> GetSpecificWeatherDataAsync(string wmo, string dataType);
}