using FlashX.Core.Domain.Campaigns.ValueObjects;

namespace FlashX.Core.Domain.Campaigns;

public sealed record CampaignMessage(
    CampaignId CampaignId,
    DateTime StartAtUtc,
    DateTime MessageCreatedAtUtc
);
