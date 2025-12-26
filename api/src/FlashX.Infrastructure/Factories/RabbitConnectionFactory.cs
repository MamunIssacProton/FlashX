using FlashX.Core.Factories;
using FlashX.Core.Options;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace FlashX.Infrastructure.Factories;

public class RabbitConnectionFactory : IRabbitConnectionFactory, IAsyncDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly ConnectionFactory _connectionFactory;
    private IConnection? _connection;
    private readonly SemaphoreSlim _connectionLock = new(1, 1);

    public RabbitMqOptions Options => _options;

    public RabbitConnectionFactory(IOptions<RabbitMqOptions> options)
    {
        _options = options.Value;
        _connectionFactory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password,
            VirtualHost = _options.VirtualHost,
            AutomaticRecoveryEnabled = true,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(10),
        };
    }

    public async Task<IConnection> CreateConnectionAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (_connection is { IsOpen: true })
            return _connection;

        await _connectionLock.WaitAsync(cancellationToken);
        try
        {
            if (_connection is { IsOpen: true })
                return _connection;

            _connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
            return _connection;
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    public async Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken = default)
    {
        var connection = await CreateConnectionAsync(cancellationToken);
        return await connection.CreateChannelAsync(cancellationToken: cancellationToken);
    }

    public async Task EnsureQueueExistsAsync(
        string queueName,
        CancellationToken cancellationToken = default
    )
    {
        using var channel = await CreateChannelAsync(cancellationToken);
        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken
        );
    }

    public async Task EnsureExchangeExistsAsync(
        string exchangeName,
        string exchangeType = ExchangeType.Direct,
        CancellationToken cancellationToken = default
    )
    {
        using var channel = await CreateChannelAsync(cancellationToken);
        await channel.ExchangeDeclareAsync(
            exchange: exchangeName,
            type: exchangeType,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken
        );
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
        {
            await _connection.CloseAsync();
            _connection.Dispose();
        }
        _connectionLock.Dispose();
        GC.SuppressFinalize(this);
    }
}
