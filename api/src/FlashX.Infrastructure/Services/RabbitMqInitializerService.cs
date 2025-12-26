using FlashX.Core.Factories;
using FlashX.Core.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FlashX.Infrastructure.Services;

/// <summary>
/// Hosted service that ensures RabbitMQ exchange and queue exist on application startup.
/// Runs once when the application starts.
/// </summary>
public class RabbitMqInitializerService : IHostedService
{
    private readonly IRabbitConnectionFactory _connectionFactory;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqInitializerService> _logger;

    public RabbitMqInitializerService(
        IRabbitConnectionFactory connectionFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqInitializerService> logger
    )
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Initializing RabbitMQ infrastructure...");

        try
        {
            using var channel = await _connectionFactory.CreateChannelAsync(cancellationToken);

            // Declare exchange
            await channel.ExchangeDeclareAsync(
                exchange: _options.ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken
            );
            _logger.LogInformation(
                "Exchange '{ExchangeName}' declared successfully",
                _options.ExchangeName
            );

            // Declare queue
            await channel.QueueDeclareAsync(
                queue: _options.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken
            );
            _logger.LogInformation("Queue '{QueueName}' declared successfully", _options.QueueName);

            // Bind queue to exchange
            await channel.QueueBindAsync(
                queue: _options.QueueName,
                exchange: _options.ExchangeName,
                routingKey: _options.QueueName,
                arguments: null,
                cancellationToken: cancellationToken
            );
            _logger.LogInformation(
                "Queue '{QueueName}' bound to exchange '{ExchangeName}' with routing key '{RoutingKey}'",
                _options.QueueName,
                _options.ExchangeName,
                _options.QueueName
            );

            _logger.LogInformation("RabbitMQ infrastructure initialized successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize RabbitMQ infrastructure");
            throw; // Fail startup if RabbitMQ setup fails
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
