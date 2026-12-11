using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SAPSec.Core.Authentication;

namespace SAPSec.Test.Common.Authentication;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTestDsiDependencies(this IServiceCollection services)
    {
        services.TryAddSingleton<TestUserOrganisation>();
        services.RemoveAll<IUserService>();
        services.RemoveAll<IDsiClient>();
        services.AddSingleton<IUserService, MockDsiUserService>();
        services.AddSingleton<IDsiClient, MockDsiApiService>();

        return services;
    }
}
