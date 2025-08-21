using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Domain.Common.Extension;

public static class WeatherStations
{
    public static readonly Dictionary<string, WeatherStation> Stations = new()
    {
        { "94672", new WeatherStation { Name = "Adelaide Airport", WMO = "94672" } },
        { "95676", new WeatherStation { Name = "Edinburgh", WMO = "95676" } },
        { "94677", new WeatherStation { Name = "Hindmarsh Island", WMO = "94677" } },
        { "94683", new WeatherStation { Name = "Kuitpo", WMO = "94683" } }
    };

    // Adelaide Airport
    public static WeatherStation GetDefaultStation() => Stations["94672"]; 

    public static WeatherStation? GetStationByWMO(string wmo)
    {
        if (string.IsNullOrWhiteSpace(wmo))
        {
            return null;
        }

        var cleanWMO = wmo.Trim();

        return Stations.TryGetValue(cleanWMO, out var station) ? station : null;
    }

    public static WeatherStation? GetStationByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var cleanName = name.Trim();

        return Stations.Values.FirstOrDefault(station => station.Name.Equals(cleanName, StringComparison.OrdinalIgnoreCase));
    }
}
