using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MyWeatherApp;

[ApiController]
[Route("[controller]")]
public sealed class WeatherForecastController : ControllerBase
{
    [HttpGet("anonymous/{city}")]
    [AllowAnonymous]
    public WeatherForecast GetAnonymous([FromRoute] string city)
    {
        return WeatherForecast.Get(city);
    }

    [HttpGet("{city}")]
    [Authorize(Policy = AuthorizationConstants.RussianOver18Policy)]
    public WeatherForecast GetByPolicy([FromRoute] string city)
    {
        return WeatherForecast.Get(city);
    }

    [HttpGet("secure/{city}")]
    [Authorize(Roles = "admin", Policy = AuthorizationConstants.RussianOver18Policy)]
    public WeatherForecast GetByRolesAndPolicy([FromRoute] string city)
    {
        return WeatherForecast.Get(city);
    }
}
