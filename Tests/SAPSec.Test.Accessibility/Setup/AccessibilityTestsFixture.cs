using Microsoft.Extensions.DependencyInjection;
using SAPSec.Core.Caching;
using SAPSec.Web.Authentication;
using Xunit;

namespace SAPSec.Test.Accessibility.Setup;

public class AccessibilityTestsFixture : IAsyncLifetime
{
    private AccessibilityTestsWebApplicationFactory? _factory;

    public string BaseUrl { get; private set; } = null!;

    public TestUserOrganisation TestUser =>
        _factory!.BrowserHostServices.GetRequiredService<TestUserOrganisation>();

    public ICache Cache => _factory!.Services.GetRequiredService<ICache>();

    public Task InitializeAsync()
    {
        _factory = new AccessibilityTestsWebApplicationFactory();

        if (_factory.Server == null) throw new InvalidOperationException("Test Server not started");

        BaseUrl = _factory.ClientOptions.BaseAddress.ToString();

        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await ClearDownAsync();
        if (_factory != null)
        {
            await _factory.DisposeAsync();
        }
    }

    public async Task ClearDownAsync()
    {
        await Cache.ClearAsync();
    }
}