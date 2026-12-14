namespace MyWeatherApp;

public readonly record struct WeatherForecast
{
    public required string City { get; init; }

    public required DateOnly Date { get; init; }

    public required int Temperature { get; init; }

    public static WeatherForecast Get(string city) => new()
    {
        City = city,
        Date = DateOnly.FromDateTime(DateTime.Now),
        Temperature = Random.Shared.Next(-20, 55),
    };
}
