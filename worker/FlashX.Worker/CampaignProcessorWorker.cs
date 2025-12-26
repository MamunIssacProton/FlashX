using System.Text;
using System.Text.Json;
using FlashX.Core.Domain.Campaigns;
using FlashX.Core.Domain.Campaigns.ValueObjects;
using FlashX.Core.Factories;
using FlashX.Core.Options;
using FlashX.Worker.Commands.Campaigns.SetCampaignProgress;
using FlashX.Worker.Commands.Products.ApplyDiscount;
using FlashX.Worker.Queries.Campaigns.GetCampaigns;
using MediatR;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FlashX.Worker;

public class CampaignProcessorWorker : BackgroundService
{
    private readonly IRabbitConnectionFactory _connectionFactory;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<CampaignProcessorWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private IChannel? _channel;

    public CampaignProcessorWorker(
        IRabbitConnectionFactory connectionFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<CampaignProcessorWorker> logger,
        IServiceScopeFactory scopeFactory
    )
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Campaign processor worker starting...");

        // Create channel for consuming
        _channel = await _connectionFactory.CreateChannelAsync(stoppingToken);

        // Ensure queue exists
        await _channel.QueueDeclareAsync(
            queue: _options.QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken
        );

        // Set prefetch count for fair dispatch
        await _channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            stoppingToken
        );

        // Create async consumer
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (sender, ea) =>
        {
            await ProcessMessageAsync(ea, stoppingToken);
        };

        // Start consuming
        await _channel.BasicConsumeAsync(
            queue: _options.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken
        );

        _logger.LogInformation(
            "Campaign processor worker started. Listening on queue: {QueueName}",
            _options.QueueName
        );

        // Keep the worker running until cancellation
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessMessageAsync(
        BasicDeliverEventArgs ea,
        CancellationToken stoppingToken
    )
    {
        var deliveryTag = ea.DeliveryTag;

        try
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);

            _logger.LogInformation("Received message: {Message}", json);

            // Deserialize the campaign message
            var message = JsonSerializer.Deserialize<CampaignMessage>(json);

            if (message is null)
            {
                _logger.LogWarning("Failed to deserialize message. Rejecting without requeue.");
                await _channel!.BasicRejectAsync(deliveryTag, requeue: false, stoppingToken);
                return;
            }

            // Process the campaign
            await ProcessCampaignAsync(message, stoppingToken);

            // Acknowledge successful processing
            await _channel!.BasicAckAsync(deliveryTag, multiple: false, stoppingToken);
            await CompleteCampaignAsync(message.CampaignId);

            _logger.LogInformation(
                "Successfully processed campaign {CampaignId}",
                message.CampaignId.Value
            );
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to parse message JSON. Rejecting without requeue.");
            await _channel!.BasicRejectAsync(deliveryTag, requeue: false, stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message. Requeuing for retry.");
            await _channel!.BasicNackAsync(
                deliveryTag,
                multiple: false,
                requeue: true,
                stoppingToken
            );
        }
    }

    private async Task CompleteCampaignAsync(CampaignId campaignId)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var campaign = await mediator.Send(new GetCampaignsQuery(campaignId));
        if (campaign is null)
            return;
        await mediator.Send(new SetCampaignProgressCommand(campaign, CampaignProgress.Completed));
    }

    private async Task ProcessCampaignAsync(
        CampaignMessage message,
        CancellationToken stoppingToken
    )
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var campaign = await mediator.Send(new GetCampaignsQuery(message.CampaignId));
        if (campaign is null)
        {
            _logger.LogWarning("Campaign not found. Rejecting without requeue.");
            return;
        }
        else
        {
            await mediator.Send(
                new SetCampaignProgressCommand(campaign, CampaignProgress.InProgress)
            );

            await mediator.Send(
                new ApplyDiscountToProductVairantCommand(
                    campaign.CampaignId,
                    campaign.DiscountPercentage
                )
            );
        }

        _logger.LogInformation(
            "Processing campaign {CampaignId} scheduled for {StartAt}",
            message.CampaignId.Value,
            message.StartAtUtc
        );

        // Simulate processing time
        await Task.Delay(100, stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Campaign processor 8 stopping...");

        if (_channel is not null)
        {
            await _channel.CloseAsync(cancellationToken);
            _channel.Dispose();
        }

        await base.StopAsync(cancellationToken);
    }
}
