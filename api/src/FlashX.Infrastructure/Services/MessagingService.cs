using System.Text;
using System.Text.Json;
using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Factories;
using FlashX.Core.Services.MessagingService;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace FlashX.Infrastructure.Services.MessagingService;

public class MessagingService : IMessagingService
{
    private readonly IRabbitConnectionFactory _connectionFactory;
    private readonly ILogger<MessagingService> _logger;

    public MessagingService(
        IRabbitConnectionFactory connectionFactory,
        ILogger<MessagingService> logger
    )
    {
        _connectionFactory = connectionFactory;
        _logger = logger;
    }

    public async Task PublishCampaignAsync(
        CampaignId campaignId,
        DateTime startAtUtc,
        string routingKey,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        // Ensure the queue exists before publishing
        await _connectionFactory.EnsureQueueExistsAsync(routingKey, cancellationToken);

        // Create a channel for this publish operation
        using var channel = await _connectionFactory.CreateChannelAsync(cancellationToken);

        var message = new CampaignMessage(campaignId, startAtUtc, DateTime.UtcNow);
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: routingKey,
            mandatory: true,
            basicProperties: new BasicProperties { Persistent = true },
            body: body,
            cancellationToken: cancellationToken
        );

        _logger.LogInformation(
            "Published campaign message {CampaignId} to queue {QueueName}",
            campaignId.Value,
            routingKey
        );
    }
}
