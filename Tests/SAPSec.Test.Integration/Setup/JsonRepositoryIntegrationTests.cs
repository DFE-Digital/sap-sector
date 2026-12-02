using Xunit.Abstractions;

namespace SAPSec.Test.Integration.Setup;

[Collection(nameof(JsonRepositoryIntegrationTestsCollection))]
public abstract class JsonRepositoryIntegrationTests(
    JsonRepositoryIntegrationTestFixture fixture,
    ITestOutputHelper outputHelper) : IAsyncLifetime
{
    protected JsonRepositoryIntegrationTestFixture Fixture => fixture;
    protected ITestOutputHelper OutputHelper => outputHelper;

    public virtual Task InitializeAsync() => Task.CompletedTask;

    public virtual async Task DisposeAsync()
    {
        await Fixture.ClearDownAsync();
    }
}
