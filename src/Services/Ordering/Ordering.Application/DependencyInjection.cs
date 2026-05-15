using BuildingBlocks.Messaging.MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;
using BuildingBlocks.Behaviour;
using Microsoft.FeatureManagement;

namespace Ordering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Register MediatR Handlers
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly());
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
            config.AddOpenBehavior(typeof(LoggingBehavior<,>));
        });

        // 2. Register Feature Management (e.g., for toggling features)
        services.AddFeatureManagement();

        // 3. Register Validators from the current assembly
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // 4. Register MassTransit Message Broker
        // Assembly.GetExecutingAssembly() will automatically find:
        // - BasketCheckoutEventHandler
        // - ProductCreatedIntegrationHandler
        services.AddMessageBroker(configuration, Assembly.GetExecutingAssembly());

        return services;
    }
}