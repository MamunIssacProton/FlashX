using FlashX.Core.Options;
using RabbitMQ.Client;

namespace FlashX.Core.Factories;

public interface IRabbitConnectionFactory
{
    Task<IConnection> CreateConnectionAsync(CancellationToken cancellationToken = default);
    Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default);
    Task EnsureQueueExistsAsync(string queueName, CancellationToken cancellationToken = default);
    Task EnsureExchangeExistsAsync(
        string exchangeName,
        string exchangeType = ExchangeType.Direct,
        CancellationToken cancellationToken = default
    );
    RabbitMqOptions Options { get; }
}
