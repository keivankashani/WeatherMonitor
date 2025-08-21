using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherMonitor.Application.Common.DTOs;
using WeatherMonitor.Application.Common.Models;
using WeatherMonitor.Domain.Entities;

namespace WeatherMonitor.Application.Common.Mapping;

public static class Mappings
{
    public static WeatherObservationDto WeatherObservationMapToDto(WeatherObservation observation)
    {
        return new WeatherObservationDto
        {
            StationName = observation.StationName,
            WMO = observation.WMO,
            LocalDateTime = observation.LocalDateTime,
            Temperature = observation.Temperature,
            ApparentTemperature = observation.ApparentTemperature,
            DewPoint = observation.DewPoint,
            Humidity = observation.Humidity,
            Pressure = observation.Pressure,
            WindDirection = observation.WindDirection,
            WindSpeed = observation.WindSpeed,
            Weather = observation.Weather
        };
    }

    public static WeatherObservation MapToWeatherObservation(BomObservationData bomData, string stationName, string wmo)
    {
        DateTime.TryParseExact(
                bomData.LocalDateTimeFull,
                "yyyyMMddHHmmss",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out var localDateTime
            );

        return new WeatherObservation
        {
            StationName = stationName,
            WMO = wmo,
            LocalDateTime = localDateTime,
            Temperature = bomData.AirTemp,
            ApparentTemperature = bomData.ApparentTemperature,
            DewPoint = bomData.DewPoint,
            Humidity = bomData.RelativeHumidity,
            Pressure = bomData.Pressure,
            WindDirection = bomData.WindDirection,
            WindSpeed = bomData.WindSpeedKmh,
            Weather = bomData.Weather
        };
    }
}