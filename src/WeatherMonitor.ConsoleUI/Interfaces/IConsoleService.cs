using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherMonitor.ConsoleUI.Interfaces;

public interface IConsoleService
{
    Task RunAsync(string[] args);
}
