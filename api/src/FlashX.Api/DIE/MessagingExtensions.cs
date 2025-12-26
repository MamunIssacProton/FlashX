using FlashX.Core.Factories;
using FlashX.Core.Services.MessagingService;
using FlashX.Infrastructure.Factories;
using FlashX.Infrastructure.Services;
using FlashX.Infrastructure.Services.MessagingService;

namespace FlashX.Api.DIE;

public static class MessagingExtensions
{
    /// <summary>
    /// Registers RabbitMQ messaging services.
    /// Requires RabbitMqOptions to be configured via AddOptions.
    /// </summary>
    public static IServiceCollection AddMessaging(this IServiceCollection services)
    {
        // Register the connection factory as singleton (manages connection pooling)
        services.AddSingleton<IRabbitConnectionFactory, RabbitConnectionFactory>();

        // Register the messaging service as scoped
        services.AddScoped<IMessagingService, MessagingService>();

        // Register hosted service to initialize RabbitMQ exchange and queue on startup
        services.AddHostedService<RabbitMqInitializerService>();

        return services;
    }
}
