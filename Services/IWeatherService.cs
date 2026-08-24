using ProductManagementTest.Common.Results;
using ProductManagementTest.DTOs.Weather;

namespace ProductManagementTest.Services;

public interface IWeatherService
{
    Task<Result<WeatherDto>> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);
}
