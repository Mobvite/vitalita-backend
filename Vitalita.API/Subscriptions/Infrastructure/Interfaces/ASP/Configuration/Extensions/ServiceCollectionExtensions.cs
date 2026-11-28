using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Options;
using Vitalita.API.Subscriptions.Application.Internal.CommandServices;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Application.Internal.Policies;
using Vitalita.API.Subscriptions.Application.Internal.QueryServices;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Repositories;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Configuration;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Services;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Simulated;
using Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Repositories;
using SubscriptionsOpenApiAssembler = Vitalita.API.Subscriptions.Interfaces.REST.Transform.LocalizedOpenApiAssembler;

namespace Vitalita.API.Subscriptions.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
///     Registers the Subscriptions bounded context with one call from <c>Program.cs</c>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    ///     Adds the repositories, application services, payment gateway and OpenAPI metadata of the Subscriptions
    ///     context.
    /// </summary>
    /// <remarks>
    ///     The payment gateway is Culqi when <c>Culqi:SecretKey</c> is configured (user-secrets in development,
    ///     <c>Culqi__SecretKey</c> in production) and the simulated gateway otherwise. A key that is not
    ///     <c>sk_test_...</c> or <c>sk_live_...</c> stops the startup.
    /// </remarks>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddSubscriptionsContext(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<CulqiSettings>()
            .Bind(configuration.GetSection(CulqiSettings.SectionName))
            .Validate(settings => settings.IsValid(),
                "Culqi__SecretKey must be a Culqi secret key (sk_test_... or sk_live_...), or be left unset to use " +
                "the simulated payment gateway.")
            .ValidateOnStart();

        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<SingleCurrentSubscriptionPolicy>();
        services.AddScoped<IPlanQueryService, PlanQueryService>();
        services.AddScoped<ISubscriptionCommandService, SubscriptionCommandService>();
        services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();
        services.AddScoped<IPaymentCommandService, PaymentCommandService>();
        services.AddScoped<IPaymentQueryService, PaymentQueryService>();

        // Anti-corruption layer: Culqi when the secret key is configured, the simulator otherwise.
        services.AddHttpClient<CulqiPaymentGateway>((serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<CulqiSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
        });
        services.AddSingleton<SimulatedPaymentGateway>();
        services.AddScoped<IPaymentGateway>(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<CulqiSettings>>().Value.IsConfigured
                ? serviceProvider.GetRequiredService<CulqiPaymentGateway>()
                : serviceProvider.GetRequiredService<SimulatedPaymentGateway>());

        // Localized OpenAPI metadata of the Plans, Subscriptions and Payments endpoints (document "v1").
        services.Configure<OpenApiOptions>("v1", options =>
        {
            options.AddOperationTransformer(SubscriptionsOpenApiAssembler.TransformOperationAsync);
            options.AddSchemaTransformer(SubscriptionsOpenApiAssembler.TransformSchemaAsync);
        });

        return services;
    }
}
