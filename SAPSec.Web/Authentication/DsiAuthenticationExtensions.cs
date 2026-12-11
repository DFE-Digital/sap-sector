using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using SAPSec.Core.Authentication;
using SAPSec.Web.Authorization;
using SAPSec.Web.Constants;
using System.Diagnostics.CodeAnalysis;

namespace SAPSec.Web.Authentication;

[ExcludeFromCodeCoverage]
public static class DsiAuthenticationExtensions
{
    private static class CookieSettings
    {
        public const string Name = "SAPSec.Auth";
    }

    private static class ClaimTypes
    {
        public const string Subject = "sub";
        public const string Email = "email";
        public const string Name = "name";
        public const string Organisation = "organisation";
        public const string Role = "role";
    }

    public static IServiceCollection AddDsiAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var dsiConfig = GetAndValidateConfiguration(configuration);

        services.Configure<DsiConfiguration>(configuration.GetSection("DsiConfiguration"));

        services
            .AddAuthentication(ConfigureAuthenticationDefaults)
            .AddCookie(options => ConfigureCookieOptions(options, dsiConfig))
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme,
                options => ConfigureOpenIdConnectOptions(options, dsiConfig));

        RegisterServices(services);

        services.AddAuthorization(o =>
        {
            const string PolicyName = "DsiAuthorizationPolicy";
            o.AddPolicy(PolicyName, policy => policy.AddRequirements(new DsiAuthorizationRequirement()));
        });
        services.AddScoped<IAuthorizationHandler, DsiAuthorizationHandler>();
        return services;
    }

    private static DsiConfiguration GetAndValidateConfiguration(IConfiguration configuration)
    {
        var dsiConfig = configuration.GetSection("DsiConfiguration").Get<DsiConfiguration>();

        if (string.IsNullOrEmpty(dsiConfig?.ClientId))
        {
            throw new InvalidOperationException("DsiConfiguration:ClientId is required");
        }

        return dsiConfig;
    }

    private static void ConfigureAuthenticationDefaults(AuthenticationOptions options)
    {
        options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    }

    private static void ConfigureCookieOptions(CookieAuthenticationOptions options, DsiConfiguration config)
    {
        options.Cookie.Name = CookieSettings.Name;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(config.TokenExpiryMinutes);
        options.SlidingExpiration = true;
        options.LoginPath = Routes.SignIn;
        options.AccessDeniedPath = Routes.AccessDenied;

        // Keep the auth cookie small - an oversized cookie is rejected by nginx with
        // "400 Request Header Or Cookie Too Large"
        options.Events.OnSigningIn = AuthCookieTrimmer.HandleSigningIn;

        // Override login redirect for unauthenticated requests
        options.Events.OnRedirectToLogin = context =>
        {
            // Set status code to 401 Unauthorized
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };

        // Override access-denied redirect for unauthorized requests
        options.Events.OnRedirectToAccessDenied = context =>
        {
            // Set status code to 403 Forbidden
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    }

    private static void ConfigureOpenIdConnectOptions(OpenIdConnectOptions options, DsiConfiguration config)
    {
        ConfigureBasicOpenIdConnectSettings(options, config);
        ConfigureOpenIdConnectScopes(options);
        ConfigureTokenValidation(options, config);
        options.Events = CreateOpenIdConnectEvents(config);
    }

    private static void ConfigureBasicOpenIdConnectSettings(OpenIdConnectOptions options, DsiConfiguration config)
    {
        options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.Authority = config.Authority;
        options.ClientId = config.ClientId;
        options.ClientSecret = config.ClientSecret;
        options.ResponseType = OpenIdConnectResponseType.Code;
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = true;
        options.CallbackPath = new PathString(config.CallbackPath);
        options.SignedOutCallbackPath = new PathString(config.SignedOutCallbackPath);
        options.RequireHttpsMetadata = config.RequireHttpsMetadata;
        options.MetadataAddress = config.MetadataAddress;
        options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
        options.MaxAge = TimeSpan.FromMinutes(config.TokenExpiryMinutes);
    }

    private static void ConfigureOpenIdConnectScopes(OpenIdConnectOptions options)
    {
        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("email");
        options.Scope.Add("profile");
        options.Scope.Add("organisation");
    }

    private static void ConfigureTokenValidation(OpenIdConnectOptions options, DsiConfiguration config)
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = config.ValidateIssuer,
            ValidIssuer = config.Issuer,
            ValidateAudience = config.ValidateAudience,
            ValidAudience = config.Audience,
            ValidateLifetime = config.ValidateLifetime,
            ClockSkew = TimeSpan.FromMinutes(5),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };
    }

    private static OpenIdConnectEvents CreateOpenIdConnectEvents(DsiConfiguration config)
    {
        return new OpenIdConnectEvents
        {
            OnRedirectToIdentityProvider = context => DsiAuthenticationHandler.HandleRedirectToIdentityProvider(context, config),
            OnMessageReceived = DsiAuthenticationHandler.HandleMessageReceived,
            OnAuthorizationCodeReceived = DsiAuthenticationHandler.HandleAuthorizationCodeReceived,
            OnTokenValidated = DsiAuthenticationHandler.HandleTokenValidated,
            OnRemoteFailure = DsiAuthenticationHandler.HandleRemoteFailure,
            OnAuthenticationFailed = DsiAuthenticationHandler.HandleAuthenticationFailed,
            OnSignedOutCallbackRedirect = DsiAuthenticationHandler.HandleSignedOutCallbackRedirect
        };
    }

    private static void RegisterServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<IUserService, UserService>();
        RegisterDsiApiClient(services);
    }

    private static void RegisterDsiApiClient(IServiceCollection services)
    {
        services.AddHttpClient<IDsiClient, DsiApiService>(ConfigureDsiApiClient);
    }

    private static void ConfigureDsiApiClient(IServiceProvider serviceProvider, HttpClient client)
    {
        var config = GetDsiConfigurationForApiClient(serviceProvider);

        client.BaseAddress = new Uri(config.ApiUri);
        client.DefaultRequestHeaders.Add("Accept", "application/json");
        client.Timeout = TimeSpan.FromSeconds(30);
    }

    private static DsiConfiguration GetDsiConfigurationForApiClient(IServiceProvider serviceProvider)
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var dsiConfig = configuration.GetSection("DsiConfiguration").Get<DsiConfiguration>();

        if (string.IsNullOrEmpty(dsiConfig?.ApiUri))
        {
            throw new InvalidOperationException("DsiConfiguration:ApiBaseUrl is required");
        }

        return dsiConfig;
    }
}
