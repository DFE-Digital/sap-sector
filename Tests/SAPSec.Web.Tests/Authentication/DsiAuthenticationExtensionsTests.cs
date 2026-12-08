using FluentAssertions;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SAPSec.Web.Authentication;

namespace SAPSec.Web.Tests.Authentication;

public class DsiAuthenticationExtensionsTests
{
    [Fact]
    public void AddDsiAuthentication_SetsMaxAgeToTokenExpiryMinutes()
    {
        const int tokenExpiryMinutes = 25;
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DsiConfiguration:ClientId"] = "test-client-id",
                ["DsiConfiguration:Authority"] = "https://test-oidc.example.com",
                ["DsiConfiguration:TokenExpiryMinutes"] = tokenExpiryMinutes.ToString()
            })
            .Build();
        var services = new ServiceCollection();

        services.AddDsiAuthentication(configuration);
        using var serviceProvider = services.BuildServiceProvider();

        var options = serviceProvider
            .GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>()
            .Get(OpenIdConnectDefaults.AuthenticationScheme);

        options.MaxAge.Should().Be(TimeSpan.FromMinutes(tokenExpiryMinutes));
    }
}
