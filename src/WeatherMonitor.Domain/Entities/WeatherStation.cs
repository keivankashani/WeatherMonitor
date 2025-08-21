using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherMonitor.Domain.Entities;

public class WeatherStation
{
    public string Name { get; set; } = string.Empty;
    public string WMO { get; set; } = string.Empty;
}
