using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WeatherMonitor.Application.Common.Models;

public class BomWeatherData
{
    [JsonPropertyName("observations")]
    public BomObservations? Observations { get; set; }
}

public class BomObservations
{
    [JsonPropertyName("notice")]
    public List<BomNotice>? Notice { get; set; }

    [JsonPropertyName("header")]
    public List<BomHeader>? Header { get; set; }

    [JsonPropertyName("data")]
    public List<BomObservationData>? Data { get; set; }
}

public class BomNotice
{
    [JsonPropertyName("copyright")]
    public string? Copyright { get; set; }

    [JsonPropertyName("copyright_url")]
    public string? CopyrightUrl { get; set; }

    [JsonPropertyName("disclaimer_url")]
    public string? DisclaimerUrl { get; set; }

    [JsonPropertyName("feedback_url")]
    public string? FeedbackUrl { get; set; }
}

public class BomHeader
{
    [JsonPropertyName("refresh_message")]
    public string? RefreshMessage { get; set; }

    [JsonPropertyName("ID")]
    public string? ID { get; set; }

    [JsonPropertyName("main_ID")]
    public string? MainID { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("state_time_zone")]
    public string? StateTimeZone { get; set; }

    [JsonPropertyName("time_zone")]
    public string? TimeZone { get; set; }

    [JsonPropertyName("product_name")]
    public string? ProductName { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }
}

public class BomObservationData
{
    [JsonPropertyName("sort_order")]
    public int SortOrder { get; set; }

    [JsonPropertyName("wmo")]
    public int? Wmo { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("history_product")]
    public string? HistoryProduct { get; set; }

    [JsonPropertyName("local_date_time")]
    public string? LocalDateTime { get; set; }

    [JsonPropertyName("local_date_time_full")]
    public string? LocalDateTimeFull { get; set; }

    [JsonPropertyName("aifstime_utc")]
    public string? AifsTimeUtc { get; set; }

    [JsonPropertyName("lat")]
    public double? Latitude { get; set; }

    [JsonPropertyName("lon")]
    public double? Longitude { get; set; }

    [JsonPropertyName("apparent_t")]
    public double? ApparentTemperature { get; set; }

    [JsonPropertyName("cloud")]
    public string? Cloud { get; set; }

    [JsonPropertyName("cloud_base_m")]
    public int? CloudBaseM { get; set; }

    [JsonPropertyName("cloud_oktas")]
    public int? CloudOktas { get; set; }

    [JsonPropertyName("cloud_type_id")]
    public int? CloudTypeId { get; set; }

    [JsonPropertyName("cloud_type")]
    public string? CloudType { get; set; }

    [JsonPropertyName("delta_t")]
    public double? DeltaT { get; set; }

    [JsonPropertyName("gust_kmh")]
    public int? GustKmh { get; set; }

    [JsonPropertyName("gust_kt")]
    public int? GustKt { get; set; }

    [JsonPropertyName("air_temp")]
    public double? AirTemp { get; set; }

    [JsonPropertyName("dewpt")]
    public double? DewPoint { get; set; }

    [JsonPropertyName("press")]
    public double? Pressure { get; set; }

    [JsonPropertyName("press_qnh")]
    public double? PressureQnh { get; set; }

    [JsonPropertyName("press_msl")]
    public double? PressureMsl { get; set; }

    [JsonPropertyName("press_tend")]
    public string? PressureTendency { get; set; }

    [JsonPropertyName("rain_trace")]
    public string? RainTrace { get; set; }

    [JsonPropertyName("rel_hum")]
    public int? RelativeHumidity { get; set; }

    [JsonPropertyName("sea_state")]
    public string? SeaState { get; set; }

    [JsonPropertyName("swell_dir_worded")]
    public string? SwellDirWorded { get; set; }

    [JsonPropertyName("swell_height")]
    public double? SwellHeight { get; set; }

    [JsonPropertyName("swell_period")]
    public int? SwellPeriod { get; set; }

    [JsonPropertyName("vis_km")]
    public string? VisibilityKm { get; set; }

    [JsonPropertyName("weather")]
    public string? Weather { get; set; }

    [JsonPropertyName("wind_dir")]
    public string? WindDirection { get; set; }

    [JsonPropertyName("wind_spd_kmh")]
    public int? WindSpeedKmh { get; set; }

    [JsonPropertyName("wind_spd_kt")]
    public int? WindSpeedKt { get; set; }
}