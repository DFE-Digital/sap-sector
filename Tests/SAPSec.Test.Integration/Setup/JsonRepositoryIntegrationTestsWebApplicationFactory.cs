using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SAPSec.Core.Caching;
using SAPSec.Infrastructure.Json;
using SAPSec.Web.Caching;

namespace SAPSec.Test.Integration.Setup;

public class JsonRepositoryIntegrationTestsWebApplicationFactory : IntegrationTestsWebApplicationFactory
{
    protected override IServiceCollection ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddJsonDependencies(configuration);
        services.AddCaching(configuration, (services, config) =>
        {
            // If caching is enabled:
            services.AddSingleton<HttpRequestCache>();
            services.AddNestedCache<HttpRequestCache, InMemoryCache>();
        });

        return services;
    }
}
