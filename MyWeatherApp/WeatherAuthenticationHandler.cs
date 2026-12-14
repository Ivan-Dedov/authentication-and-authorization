using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MyWeatherApp;

public sealed class WeatherAuthenticationOptions : AuthenticationSchemeOptions;

public sealed class WeatherAuthenticationHandler : AuthenticationHandler<WeatherAuthenticationOptions>
{
    public WeatherAuthenticationHandler(IOptionsMonitor<WeatherAuthenticationOptions> options, ILoggerFactory logger, UrlEncoder encoder) : base(options, logger, encoder)
    {
    }

    // ВНИМАНИЕ!
    // Код сделан только для демонстрации!
    // В Production следует использовать стандартные механизмы аутентификации (JWT, OAuth, Cookie или другие)! 
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var weatherAuthHeader = Context.Request.Headers[AuthenticationConstants.WeatherAuthenticationHeader];

        if (weatherAuthHeader.Count != 1)
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        // Считаем, что в хэдере должна быть строка, в которой через запятую указана страна и возраст
        var parts = weatherAuthHeader.ToString().Split(",");
        if (parts.Length != 2)
        {
            return Task.FromResult(AuthenticateResult.Fail("Malformed header"));
        }

        var country = parts[0];
        var age = parts[1];

        var claims = new List<Claim>
        {
            new(ClaimTypes.Country, country),
            new(WeatherClaims.Age, age),
        };

        // Получаем роль в другом хэдере
        var weatherAuthRoleHeader = Context.Request.Headers[AuthenticationConstants.WeatherAuthenticationRoleHeader];
        if (weatherAuthRoleHeader.Any())
        {
            claims.Add(new Claim(ClaimTypes.Role, weatherAuthRoleHeader.ToString()));
        }

        // Обязательно передаем AuthenticationType - иначе User.IsAuthenticated будет false!
        var identity = new ClaimsIdentity(claims, AuthenticationConstants.WeatherAuthenticationType);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, AuthenticationConstants.WeatherAuthenticationScheme);
        var success = AuthenticateResult.Success(ticket);
        return Task.FromResult(success);
    }
}
