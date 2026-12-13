using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyWeatherApp;

[ApiController]
[Route("[controller]")]
public sealed class WeatherForecastController : ControllerBase
{
    [HttpGet("{city}")]
    [Authorize(Policy = AuthorizationConstants.RussianOver18Policy)]
    public WeatherForecast Get([FromRoute] string city)
    {
        return WeatherForecast.Get(city);
    }
}
