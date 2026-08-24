using Microsoft.AspNetCore.Mvc;
using ProductManagementTest.DTOs.Weather;
using ProductManagementTest.Services;

namespace ProductManagementTest.Controllers;

public sealed class WeatherController(IWeatherService weatherService) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(string city, CancellationToken cancellationToken)
    {
        var result = await weatherService.GetCurrentWeatherAsync(city, cancellationToken);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(nameof(city), result.Error ?? "Unable to retrieve weather.");
            return View();
        }

        return View(result.Value);
    }
}
