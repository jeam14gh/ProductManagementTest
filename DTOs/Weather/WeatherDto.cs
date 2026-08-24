namespace ProductManagementTest.DTOs.Weather;

public sealed record WeatherDto(
    string City,
    double Latitude,
    double Longitude,
    double Temperature,
    double WindSpeed,
    int WeatherCode,
    string WeatherDescription);
