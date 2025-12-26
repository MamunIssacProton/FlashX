using FlashX.Core.Domain.Campaigns.ValueObjects;

namespace FlashX.Core.Services.MessagingService;

public interface IMessagingService
{
    Task PublishCampaignAsync(
        CampaignId campaignId,
        DateTime startAtUtc,
        string routingKey,
        CancellationToken cancellationToken = default
    );
}
