using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ProductManagementTest.Common.Results;
using ProductManagementTest.DTOs.Weather;

namespace ProductManagementTest.Services;

public sealed class OpenMeteoWeatherService(HttpClient httpClient, ILogger<OpenMeteoWeatherService> logger) : IWeatherService
{
    public async Task<Result<WeatherDto>> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city)) return Result<WeatherDto>.Failure("City is required.");

        var geocodingUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city.Trim())}&count=1&language=en&format=json";
        var location = await httpClient.GetFromJsonAsync<GeocodingResponse>(geocodingUrl, cancellationToken);
        var result = location?.Results?.FirstOrDefault();
        if (result is null) return Result<WeatherDto>.Failure("City not found.");

        var weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={result.Latitude}&longitude={result.Longitude}&current=temperature_2m,wind_speed_10m,weather_code&timezone=auto";
        var weather = await httpClient.GetFromJsonAsync<WeatherResponse>(weatherUrl, cancellationToken);
        if (weather?.Current is null) return Result<WeatherDto>.Failure("Weather data is unavailable.");

        logger.LogInformation("Weather retrieved for {City}", result.Name);
        return Result<WeatherDto>.Success(new WeatherDto(
            result.Name, result.Latitude, result.Longitude,
            weather.Current.Temperature, weather.Current.WindSpeed,
            weather.Current.WeatherCode, DescribeWeather(weather.Current.WeatherCode)));
    }

    private static string DescribeWeather(int code) => code switch
    {
        0 => "Clear sky",
        1 or 2 or 3 => "Mainly clear / partly cloudy",
        45 or 48 => "Fog",
        51 or 53 or 55 => "Drizzle",
        61 or 63 or 65 => "Rain",
        71 or 73 or 75 => "Snow",
        80 or 81 or 82 => "Rain showers",
        95 => "Thunderstorm",
        96 or 99 => "Thunderstorm with hail",
        _ => "Unknown conditions"
    };

    private sealed class GeocodingResponse { [JsonPropertyName("results")] public List<LocationResult>? Results { get; set; } }
    private sealed class LocationResult
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("latitude")] public double Latitude { get; set; }
        [JsonPropertyName("longitude")] public double Longitude { get; set; }
    }
    private sealed class WeatherResponse { [JsonPropertyName("current")] public CurrentWeather? Current { get; set; } }
    private sealed class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")] public double Temperature { get; set; }
        [JsonPropertyName("wind_speed_10m")] public double WindSpeed { get; set; }
        [JsonPropertyName("weather_code")] public int WeatherCode { get; set; }
    }
}
