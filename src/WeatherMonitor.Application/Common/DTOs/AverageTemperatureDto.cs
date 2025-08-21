using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherMonitor.Application.Common.DTOs;

public class AverageTemperatureDto
{
    public string StationName { get; set; } = string.Empty;
    public string WMO { get; set; } = string.Empty;
    public double AverageTemperature { get; set; }
    public int HoursCalculated { get; set; }
    public DateTime CalculatedAt { get; set; } = DateTime.Now;
}
