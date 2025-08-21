using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherMonitor.Application.Common.Settings;

public class AppConfigurationSettings
{
    public WeatherApiSettings WeatherApiSettings { get; set; } = new WeatherApiSettings();
    public string DefaultWeatherStationName { get; set; } = "Adelaide Airport";
    public string DefaultWeatherStationWMO { get; set; } = "94672";
}

public class WeatherApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string UrlId { get; set; } = string.Empty;
    public int Hour { get; set; } = 72;
}
